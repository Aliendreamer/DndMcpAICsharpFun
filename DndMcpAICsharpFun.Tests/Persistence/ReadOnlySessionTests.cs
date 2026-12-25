using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class ReadOnlySessionTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long OwnerId = 1;
    private const long InviteeId = 2;
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var id in new[] { OwnerId, InviteeId })
            db.Users.Add(new User(id, $"user{id}")
            {
                KeycloakSubject = $"sub-{id}",
                Email = $"user{id}@example.com",
                CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task InsertNoteAsync(long campaignId)
    {
        await using var db = new TestDb(pg).CreateDbContext();
        db.Notes.Add(new Note
        {
            UserId = OwnerId,
            CampaignId = campaignId,
            Title = "t",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(Ct);
    }

    private async Task<int> NoteCountAsync()
    {
        await using var db = pg.NewContext();
        return await db.Notes.CountAsync(Ct);
    }

    [Fact]
    public async Task A_read_only_session_cannot_insert()
    {
        var campaign = await pg.CampaignAsync(OwnerId);
        using var scope = pg.Session.RunAsUser(OwnerId, readOnly: true);

        var act = () => InsertNoteAsync(campaign);

        var thrown = await act.Should().ThrowAsync<LookOnlyException>();
        thrown.Which.InnerException.Should().BeOfType<Npgsql.PostgresException>("the original database refusal is kept");
        (await NoteCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task A_read_only_session_cannot_call_a_definer_function()
    {
        var campaign = await pg.CampaignAsync(OwnerId);
        using var scope = pg.Session.RunAsUser(OwnerId, readOnly: true);

        var act = async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            await db.Database.SqlQuery<string>(
                $"SELECT app_invite_member({campaign}, {"user2@example.com"}, {"Player"}) AS \"Value\"").ToListAsync(Ct);
        };

        await act.Should().ThrowAsync<LookOnlyException>();
        await using var check = pg.NewContext();
        (await check.CampaignMembers.CountAsync(m => m.UserId == InviteeId, Ct)).Should().Be(0);
    }

    [Fact]
    public async Task System_mode_inside_a_read_only_session_stays_read_only()
    {
        var campaign = await pg.CampaignAsync(OwnerId);
        using var scope = pg.Session.RunAsUser(OwnerId, readOnly: true);
        using var system = pg.Session.EnterSystemMode("test-system-inside-view");

        pg.Session.IsReadOnly.Should().BeTrue();
        var act = () => InsertNoteAsync(campaign);

        await act.Should().ThrowAsync<LookOnlyException>();
    }

    [Fact]
    public async Task Allow_write_system_mode_can_write_inside_a_read_only_session()
    {
        var campaign = await pg.CampaignAsync(OwnerId);
        using var scope = pg.Session.RunAsUser(OwnerId, readOnly: true);
        using var system = pg.Session.EnterSystemMode("test-allow-write", allowWrite: true);

        pg.Session.IsReadOnly.Should().BeFalse();
        await InsertNoteAsync(campaign);

        (await NoteCountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task A_pooled_connection_writes_again_after_a_read_only_use()
    {
        var campaign = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(OwnerId, readOnly: true))
        {
            var act = () => InsertNoteAsync(campaign);
            await act.Should().ThrowAsync<LookOnlyException>();
        }

        using (pg.Session.RunAsUser(OwnerId))
            await InsertNoteAsync(campaign);

        (await NoteCountAsync()).Should().Be(1);
    }

    [Fact]
    public void A_user_scope_inside_a_read_only_session_stays_read_only()
    {
        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        using (session.RunAsUser(OwnerId, readOnly: true))
        {
            using (session.RunAsUser(InviteeId, isAdmin: false))
                session.IsReadOnly.Should().BeTrue();
            session.IsReadOnly.Should().BeTrue();
        }
        using (session.RunAsUser(OwnerId))
            session.IsReadOnly.Should().BeFalse();
    }

    [Fact]
    public void Only_the_view_end_uses_allowWrite()
    {
        var root = AppContext.BaseDirectory;
        while (root is not null && !File.Exists(Path.Combine(root, "DndMcpAICsharpFun.csproj")))
            root = Path.GetDirectoryName(root);
        root.Should().NotBeNull();

        var hits = Directory.EnumerateFiles(root!, "*.cs", SearchOption.AllDirectories)
            .Where(f => !Path.GetRelativePath(root!, f).Split(Path.DirectorySeparatorChar).Any(p =>
                p is "bin" or "obj" or ".wt" or "DndMcpAICsharpFun.Tests"))
            .Where(f => AsksToWrite(File.ReadAllText(f)))
            .Select(f => Path.GetRelativePath(root!, f).Replace('\\', '/'))
            .ToList();

        hits.Should().Equal("Features/Auth/ViewAs/ViewAsRepository.cs");
    }

    [Fact]
    public void The_allowWrite_guard_sees_every_way_of_passing_it()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var call in new[]
                 {
                     "session.EnterSystemMode(\"x\", allowWrite: true);",
                     "session.EnterSystemMode(\"x\", allowWrite:true);",
                     "session.EnterSystemMode(\"x\", false, true);",
                     "session.EnterSystemMode(Reason(a, b), allowWrite: write);",
                     "session\n    .EnterSystemMode(\n        \"x\", quiet: true,\n        allowWrite: true);",
                 })
            AsksToWrite(call).Should().BeTrue(call);
        foreach (var call in new[]
                 {
                     "using (session.EnterSystemMode(\"x\")) { Do(a, b, c); }",
                     "session.EnterSystemMode(\"x\", quiet: true);",
                     "session.EnterSystemMode(Reason(a, b, c), true);",
                     "public IDisposable EnterSystemMode(string reason, bool quiet = false, bool allowWrite = false)",
                 })
            AsksToWrite(call).Should().BeFalse(call);
    }

    // A call (the declaration has no dot before it) that names allowWrite or passes a third argument. The arguments
    // may hold parentheses; commas inside those do not count.
    private static bool AsksToWrite(string text) =>
        System.Text.RegularExpressions.Regex
            .Matches(text, @"\.\s*EnterSystemMode\s*\((?<args>(?>[^()]+|\((?<depth>)|\)(?<-depth>))*)\)")
            .Select(m => System.Text.RegularExpressions.Regex.Replace(
                m.Groups["args"].Value, @"\((?>[^()]+|\((?<depth>)|\)(?<-depth>))*\)", ""))
            .Any(args => args.Contains("allowWrite", StringComparison.Ordinal) || args.Count(c => c == ',') >= 2);
}