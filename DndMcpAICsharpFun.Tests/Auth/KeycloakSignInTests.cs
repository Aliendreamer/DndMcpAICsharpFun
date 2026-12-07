using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class KeycloakSignInTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly UserRepository _repo = new(new TestDb(pg));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static ClaimsPrincipal Keycloak(string? sub, string? username, string? email, params string[] roles)
    {
        var claims = new List<Claim>();
        if (sub is not null) claims.Add(new Claim("sub", sub));
        if (username is not null) claims.Add(new Claim("preferred_username", username));
        if (email is not null) claims.Add(new Claim("email", email));
        claims.AddRange(roles.Select(r => new Claim(KeycloakSignIn.RolesClaim, r)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "oidc"));
    }

    [Fact]
    public async Task Principal_FirstSignIn_CreatesUserAndSetsLocalId()
    {
        var ct = TestContext.Current.CancellationToken;

        var principal = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s1", "alice", "a@x", "dnd-admin"), _repo, ct);

        var id = long.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await using var db = pg.NewContext();
        var row = await db.Users.SingleAsync(u => u.Id == id, ct);
        row.KeycloakSubject.Should().Be("s1");
        row.Username.Should().Be("alice");
        row.Email.Should().Be("a@x");
        principal.Identity!.Name.Should().Be("alice");
        principal.IsInRole("dnd-admin").Should().BeTrue();
    }

    [Fact]
    public async Task Principal_SecondSignIn_ReusesRowAndUpdatesEmail()
    {
        var ct = TestContext.Current.CancellationToken;
        var first = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s1", "alice", "a@x"), _repo, ct);

        var second = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s1", "alice", "b@x"), _repo, ct);

        second.FindFirstValue(ClaimTypes.NameIdentifier).Should().Be(first.FindFirstValue(ClaimTypes.NameIdentifier));
        await using var db = pg.NewContext();
        var rows = await db.Users.ToListAsync(ct);
        rows.Should().ContainSingle().Which.Email.Should().Be("b@x");
    }

    [Fact]
    public async Task Upsert_DifferentSubjectSameUsername_CreatesSeparateRow()
    {
        var ct = TestContext.Current.CancellationToken;
        var evalId = await _repo.CreateAsync("eval", ct);

        var principal = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s2", "eval", null), _repo, ct);

        long.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!).Should().NotBe(evalId);
        await using var db = pg.NewContext();
        (await db.Users.SingleAsync(u => u.Id == evalId, ct)).KeycloakSubject.Should().BeNull();
        (await db.Users.CountAsync(ct)).Should().Be(2);
    }

    [Fact]
    public async Task Principal_NoRolesClaim_NoRoleClaims()
    {
        var ct = TestContext.Current.CancellationToken;

        var principal = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s3", "bob", null), _repo, ct);

        principal.FindAll(ClaimTypes.Role).Should().BeEmpty();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(AuthExtensions.AddAdminPolicy);
        await using var sp = services.BuildServiceProvider();
        (await sp.GetRequiredService<IAuthorizationService>().AuthorizeAsync(principal, AuthPolicies.Admin))
            .Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task Principal_MissingSub_Throws()
    {
        var act = () => KeycloakSignIn.ToLocalPrincipalAsync(Keycloak(null, "alice", null), _repo, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task EvalResolver_FindsSeededEvalUser()
    {
        var ct = TestContext.Current.CancellationToken;
        var resolver = new RepositoryEvalUserResolver(_repo);
        (await resolver.ResolveTestUserAsync(ct)).Should().BeNull();

        var id = await _repo.CreateAsync("eval", ct);

        (await resolver.ResolveTestUserAsync(ct)).Should().Be(id);
    }

    [Theory]
    [InlineData(null, "/")]
    [InlineData("", "/")]
    [InlineData("/campaigns", "/campaigns")]
    [InlineData("/heroes?x=1", "/heroes?x=1")]
    [InlineData("//evil.example", "/")]
    [InlineData("/\\evil.example", "/")]
    [InlineData("https://evil.example", "/")]
    [InlineData("campaigns", "/")]
    public void SafeReturnUrl_AcceptsOnlyLocalPaths(string? input, string expected) =>
        AppExtensions.SafeReturnUrl(input).Should().Be(expected);

    [Fact]
    public void KeycloakOptions_EmptyClientSecret_FailsValidation()
    {
        var services = new ServiceCollection();
        services.AddOptions<KeycloakOptions>().ValidateDataAnnotations();
        using var sp = services.BuildServiceProvider();

        var act = () => sp.GetRequiredService<IOptions<KeycloakOptions>>().Value;

        act.Should().Throw<OptionsValidationException>();
    }
}
