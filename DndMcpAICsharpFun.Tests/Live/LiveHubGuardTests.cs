using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.SignalR.Client;

namespace DndMcpAICsharpFun.Tests.Live;

[Collection("postgres")]
public sealed class LiveHubGuardTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private LiveTestHost _host = null!;
    private long _user;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _user = await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync("user", Ct);
        _host = await LiveTestHost.StartAsync(pg, Ct);
    }

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    [Fact]
    public async Task NotSignedIn_IsRefusedWith401()
    {
        var (conn, _) = _host.Client(null);
        await using var _ = conn;

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => conn.StartAsync(Ct));

        ex.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task OtherOrigin_IsRefusedWith403()
    {
        var (conn, _) = _host.Client(_user, origin: "http://evil.example");
        await using var _ = conn;

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => conn.StartAsync(Ct));

        ex.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData("http://localhost")]
    [InlineData(null)]
    public async Task SameOrigin_And_NoOrigin_Connect(string? origin)
    {
        var (conn, _) = _host.Client(_user, origin: origin);
        await using var _ = conn;

        await conn.StartAsync(Ct);

        conn.State.Should().Be(HubConnectionState.Connected);
    }

    [Theory]
    [InlineData("http://localhost", "https://localhost", true)]
    [InlineData("https://localhost", "http://localhost", true)]
    [InlineData("http://localhost:5101", "http://localhost:5101", true)]
    [InlineData("http://localhost:5101", "http://localhost:5102", false)]
    [InlineData("http://localhost:5101", "http://localhost", false)]
    [InlineData("http://localhost", "http://localhost:8080", false)]
    [InlineData("http://localhost", "http://evil.example", false)]
    [InlineData("http://localhost", "null", false)]
    public async Task Origin_IsComparedByHost_AndByPortOnlyWhenTheHostHeaderHasOne(string baseUrl, string origin, bool allowed)
    {
        var (conn, _) = _host.Client(_user, origin: origin, baseUrl: baseUrl);
        await using var _ = conn;

        if (allowed)
        {
            await conn.StartAsync(Ct);
            conn.State.Should().Be(HubConnectionState.Connected);
            return;
        }

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => conn.StartAsync(Ct));
        ex.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }
}
