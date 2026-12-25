using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests;
using DndMcpAICsharpFun.Tests.Infrastructure;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

using Npgsql;

using Testcontainers.Qdrant;

namespace DndMcpAICsharpFun.BrowserTests;

/// <summary>
/// The real app on <see cref="BaseUrl"/> inside the test process, with everything it talks to made for this run: its own
/// database, the test Keycloak, a new Qdrant and temporary folders. Plus one headless Chromium.
/// </summary>
public sealed class BrowserApp(PostgresServer postgres) : IAsyncLifetime
{
    private const int Port = 5199;
    public const string BaseUrl = "http://localhost:5199";
    private const string Environment_ = "BrowserTests";

    /// <summary>A closed port: every service a path does not need.</summary>
    private const string Nowhere = "http://127.0.0.1:1";

    private readonly KeycloakFixture _keycloak = new();
    private readonly QdrantContainer _qdrant = new QdrantBuilder("qdrant/qdrant:v1.20.4").Build();
    private readonly string _folder = Directory.CreateTempSubdirectory("dnd-browser-").FullName;
    private string _ownerConnection = "";
    private Factory? _factory;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public IServiceProvider Services => _factory!.Services;

    public IBrowser Browser => _browser!;

    /// <summary>The test Keycloak as the browser sees it. "localhost", as in the real setup, so both are one site.</summary>
    public string KeycloakAddress { get; private set; } = "";

    public async ValueTask InitializeAsync()
    {
        InstallBrowser();
        await Task.WhenAll(_keycloak.InitializeAsync().AsTask(), _qdrant.StartAsync());
        var database = await postgres.RentAsync();
        _ownerConnection = postgres.OwnerConnectionString(database);
        var keycloak = new UriBuilder(_keycloak.BaseAddress);
        if (keycloak.Host == "127.0.0.1") keycloak.Host = "localhost";
        KeycloakAddress = keycloak.Uri.GetLeftPart(UriPartial.Authority);

        var db = new NpgsqlConnectionStringBuilder(_ownerConnection);
        SetSettings(db);
        // Before the app starts: its hosted services write to what the settings name.
        string[] ownHosts = [db.Host!, _qdrant.Hostname];
        var project = Path.GetDirectoryName(TestPaths.RepoFile("DndMcpAICsharpFun.csproj"))!;
        SettingsGuard.Check(
            new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(project, "Config", "appsettings.json"))
                .AddJsonFile(Path.Combine(project, "Config", $"appsettings.{Environment_}.json"), optional: true)
                .AddEnvironmentVariables()
                .Build(),
            ownHosts);

        _factory = new Factory();
        _factory.UseKestrel(Port);
        _factory.StartServer();
        var environment = Services.GetRequiredService<IHostEnvironment>().EnvironmentName;
        if (environment != Environment_) throw new InvalidOperationException($"The app runs as '{environment}'.");
        SettingsGuard.Check(Services.GetRequiredService<IConfiguration>(), ownHosts);

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
    }

    /// <summary>Downloads the headless Chromium of this Playwright version when it is not there; needs no pwsh.</summary>
    private static void InstallBrowser()
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "--only-shell", "chromium"]);
        if (exit != 0) throw new InvalidOperationException($"Installing Chromium failed with exit code {exit}.");
    }

    private void SetSettings(NpgsqlConnectionStringBuilder db)
    {
        var mcpKey = Guid.NewGuid().ToString("N");
        foreach (var (key, value) in new Dictionary<string, string>
        {
            ["ASPNETCORE_ENVIRONMENT"] = Environment_,
            ["DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE"] = "false",
            ["Kestrel__Endpoints__Http__Url"] = BaseUrl,
            ["Postgres__Host"] = db.Host!,
            ["Postgres__Port"] = db.Port.ToString(),
            ["Postgres__Database"] = db.Database!,
            ["Postgres__Username"] = db.Username!,
            ["Postgres__Password"] = db.Password!,
            ["Postgres__AppUser"] = PostgresFixture.AppRole,
            ["Postgres__AppPassword"] = PostgresFixture.AppRole,
            ["Qdrant__Host"] = _qdrant.Hostname,
            ["Qdrant__Port"] = _qdrant.GetMappedPublicPort(6334).ToString(),
            ["Keycloak__Authority"] = $"{KeycloakAddress}/realms/Dnd",
            ["Keycloak__BackchannelUrl"] = "",
            ["Keycloak__ClientSecret"] = KeycloakFixture.WebClientSecret,
            ["Keycloak__AppBaseUrl"] = BaseUrl + "/",
            ["Keycloak__McpAudience"] = BaseUrl + "/mcp",
            ["Mcp__ApiKey"] = mcpKey,
            ["McpClient__ApiKey"] = mcpKey,
            ["McpClient__Url"] = BaseUrl + "/mcp",
            ["Admin__ApiKey"] = Guid.NewGuid().ToString("N"),
            ["Reranker__Enabled"] = "false",
            ["OpenTelemetry__Enabled"] = "false",
            ["Langfuse__Enabled"] = "false",
            ["Ollama__BaseUrl"] = Nowhere,
            ["SearXNG__Url"] = Nowhere,
            ["BookExtractor__ServiceUrl"] = Nowhere,
            ["MapGeneration__ServiceUrl"] = "",
            ["MapGeneration__BaseUrl"] = "",
            ["Ingestion__BooksPath"] = Folder("books"),
            ["EntityExtraction__CanonicalDirectory"] = Folder("canonical"),
            ["EntityIngestion__CanonicalDirectory"] = Folder("canonical"),
            ["Eval__CasesDir"] = Folder("eval-cases"),
            ["Eval__ReportsDir"] = Folder("eval-reports"),
            ["DataProtection__KeysPath"] = Folder("keys"),
            ["Serilog__WriteTo__1__Args__path"] = Path.Combine(_folder, "service.log"),
            ["Serilog__MinimumLevel__Default"] = "Warning",
            ["RateLimit__RequestsPerMinute"] = "10000",
        })
            Environment.SetEnvironmentVariable(key, value);
    }

    private string Folder(string name) => Directory.CreateDirectory(Path.Combine(_folder, name)).FullName;

    /// <summary>The owner login: for reading what a sign-in made.</summary>
    public AppDbContext NewOwnerContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_ownerConnection).Options);

    /// <summary>The app's own services as that user, so row-level security applies as it does on a page.</summary>
    public async Task<T> AsUserAsync<T>(long userId, Func<IServiceProvider, Task<T>> act)
    {
        await using var scope = Services.CreateAsyncScope();
        using var _ = scope.ServiceProvider.GetRequiredService<DbSessionContext>().RunAsUser(userId);
        return await act(scope.ServiceProvider);
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null) await _browser.DisposeAsync();
        _playwright?.Dispose();
        if (_factory is not null) await _factory.DisposeAsync();
        await _keycloak.DisposeAsync();
        await _qdrant.DisposeAsync();
        await postgres.DisposeAsync();
        Directory.Delete(_folder, recursive: true);
    }

    private sealed class Factory : WebApplicationFactory<global::Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(Environment_);
            // Outside Development the scripts and styles of a build are only served when asked for.
            builder.UseStaticWebAssets();
        }
    }
}

/// <summary>One app for all paths, and one path at a time.</summary>
[CollectionDefinition(Name)]
public sealed class BrowserCollection : ICollectionFixture<BrowserApp>
{
    public const string Name = "browser";
}