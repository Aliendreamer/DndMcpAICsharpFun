using System.Data.Common;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

using SkiaSharp;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

[Collection("postgres")]
public sealed class MapServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly byte[] Junk = [1, 2, 3, 4];

    private readonly FakeMapImageStore _store = new();
    private readonly RecordingAnnouncer _live = new();
    private readonly CapturingLog _log = new();

    public async ValueTask InitializeAsync() => await MapWorld.ResetAsync(pg);

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private sealed class CapturingLog : ILogger<MapService>
    {
        public List<string> Lines { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Lines.Add($"{formatter(state, exception)} {exception}");
    }

    /// <summary>Throws right after the database has stored a transaction, as a lost connection can.</summary>
    private sealed class LostAfterCommit : DbTransactionInterceptor
    {
        public override Task TransactionCommittedAsync(
            DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("connection lost");
    }

    /// <summary>The same, once, with an error the database is asked again after.</summary>
    private sealed class LostOnceAfterCommit : DbTransactionInterceptor
    {
        private int _lost;

        public override Task TransactionCommittedAsync(
            DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default) =>
            Interlocked.Exchange(ref _lost, 1) == 0 ? throw new TimeoutException("connection lost") : Task.CompletedTask;
    }

    private sealed class Intercepted(PostgresFixture pg, IInterceptor lost) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() =>
            new(new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(pg.AppConnectionString, o => o.EnableRetryOnFailure())
                .AddInterceptors(new DbSessionInterceptor(pg.Session), lost).Options);
    }

    private MapService Service(IDbContextFactory<AppDbContext>? rows = null) =>
        new(_store, new MapImages(), new MapLibraryRepository(rows ?? new TestDb(pg), TimeProvider.System, _live),
            pg.Session, _log);

    private async Task<string?> UploadAsAsync(
        long user, string name, byte[] file, MapService? service = null, CancellationToken? ct = null)
    {
        using var _ = pg.Session.RunAsUser(user);
        return await (service ?? Service()).UploadAsync(user, name, file, ct ?? Ct);
    }

    private static byte[] Png(int width = 8, int height = 6)
    {
        using var bitmap = new SKBitmap(width, height);
        bitmap.Erase(SKColors.Olive);
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return encoded.ToArray();
    }

    /// <summary>The account is closed while its upload runs, so the row is refused.</summary>
    private async Task GoneAsync(long user)
    {
        await using var db = pg.NewContext();
        await db.Users.Where(u => u.Id == user).ExecuteDeleteAsync(Ct);
    }

    [Fact]
    public async Task An_upload_stores_the_pictures_and_then_the_row()
    {
        (await UploadAsAsync(PlayerId, " Crypt ", Png())).Should().BeNull();

        var row = (await MapWorld.LibraryRowsAsync(pg, PlayerId)).Should().ContainSingle().Subject;
        var (image, stored) = _store.Stored.Should().ContainSingle().Subject;
        image.Should().Be(new MapImageRef(PlayerId, row.ImageKey));
        (row.Name, row.Source, row.Width, row.Height).Should().Be(("Crypt", MapSource.Uploaded, 8, 6));
        row.Bytes.Should().Be(stored.Picture.Full.Length);
        _store.Calls.Should().Equal("save");
    }

    [Fact]
    public async Task Keeping_a_drawn_picture_takes_the_same_path()
    {
        var picture = new MapPicture([1, 2, 3], [4], 16, 9);

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().KeepAsync(OwnerId, "Harbour", picture, Ct)).Should().BeNull();

        var row = (await MapWorld.LibraryRowsAsync(pg)).Single();
        (row.Source, row.Bytes, row.Width, row.Height).Should().Be((MapSource.Generated, 3L, 16, 9));
        _store.Stored[new MapImageRef(OwnerId, row.ImageKey)].Picture.Should().BeSameAs(picture);
    }

    [Fact]
    public async Task The_name_is_checked_first()
    {
        using var _ = pg.Session.RunAsUser(StrangerId, readOnly: true);
        (await Service().UploadAsync(StrangerId, " ", Junk, Ct)).Should().Be(MapLibraryRepository.NameMissing);
        (await Service().KeepAsync(StrangerId, new string('x', 121), new MapPicture([1], [2], 1, 1), Ct))
            .Should().Be(MapLibraryRepository.NameTooLong);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_look_only_session_is_refused_before_the_database_is_asked()
    {
        var rows = new HookedDbFactory(new TestDb(pg), _ => { });

        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var upload = () => Service(rows).UploadAsync(OwnerId, "Crypt", Junk, Ct);
        var keep = () => Service(rows).KeepAsync(OwnerId, "Crypt", new MapPicture([1], [2], 1, 1), Ct);

        await upload.Should().ThrowExactlyAsync<LookOnlyException>();
        await keep.Should().ThrowExactlyAsync<LookOnlyException>();
        rows.Calls.Should().Be(0);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task Asking_as_another_user_is_refused()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        (await Service().UploadAsync(OwnerId, "Crypt", Png(), Ct)).Should().Be(MapService.NotAllowed);
        (await Service().WhyNotAddAsync(OwnerId, Ct)).Should().Be(MapService.NotAllowed);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_full_library_is_told_before_its_picture_is_read()
    {
        await MapWorld.LibraryAsync(pg, OwnerId, 200);

        (await UploadAsAsync(OwnerId, "Crypt", Junk)).Should().Be(MapLibraryRepository.TooMany);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_bad_file_is_reported_as_a_bad_file_even_when_the_store_is_down()
    {
        _store.FailSave = true;

        (await UploadAsAsync(OwnerId, "Crypt", Junk)).Should().Be(MapImages.NotAPicture);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_store_that_is_down_adds_no_row()
    {
        _store.FailSave = true;

        (await UploadAsAsync(OwnerId, "Crypt", Png())).Should().Be(MapService.StoreDown);

        (await MapWorld.LibraryRowsAsync(pg)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_refused_row_takes_its_pictures_away()
    {
        _store.OnSave = () => GoneAsync(OwnerId);

        (await UploadAsAsync(OwnerId, "Crypt", Png())).Should().Be(MapService.NotAllowed);

        _store.Deleted.Should().Equal(_store.Saved);
        _store.Stored.Should().BeEmpty();
        _store.DeleteCouldBeCancelled.Should().BeFalse();
    }

    [Fact]
    public async Task A_library_that_filled_up_meanwhile_answers_so()
    {
        await MapWorld.LibraryAsync(pg, OwnerId, 199);
        _store.OnSave = () => MapWorld.LibraryAsync(pg);

        (await UploadAsAsync(OwnerId, "Crypt", Png())).Should().Be(MapLibraryRepository.TooMany);

        _store.Deleted.Should().Equal(_store.Saved);
    }

    [Fact]
    public async Task A_cancelled_upload_takes_its_pictures_away()
    {
        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        _store.OnSave = cancel.CancelAsync;

        var upload = () => UploadAsAsync(OwnerId, "Crypt", Png(), ct: cancel.Token);

        await upload.Should().ThrowAsync<OperationCanceledException>();
        _store.Deleted.Should().ContainSingle().Which.Should().Be(_store.Saved.Single());
        (await MapWorld.LibraryRowsAsync(pg)).Should().BeEmpty();
    }

    [Fact]
    public async Task An_error_from_the_row_takes_the_pictures_away()
    {
        // The repository opens one context for the room, then one for the row.
        var rows = new HookedDbFactory(new TestDb(pg), call =>
        {
            if (call == 2) throw new InvalidOperationException("db down");
        });

        var upload = () => UploadAsAsync(OwnerId, "Crypt", Png(), Service(rows));

        (await upload.Should().ThrowAsync<InvalidOperationException>()).WithMessage("db down");
        _store.Deleted.Should().Equal(_store.Saved);
    }

    [Fact]
    public async Task Pictures_stay_when_the_row_cannot_be_looked_for()
    {
        var rows = new HookedDbFactory(new TestDb(pg), call =>
        {
            if (call >= 2) throw new InvalidOperationException($"db down {call}");
        });

        var upload = () => UploadAsAsync(OwnerId, "Crypt", Png(), Service(rows));

        (await upload.Should().ThrowAsync<InvalidOperationException>()).WithMessage("db down 2");
        _store.Calls.Should().Equal("save");
    }

    [Fact]
    public async Task Pictures_stay_when_the_row_was_stored_although_the_caller_saw_an_error()
    {
        var rows = new Intercepted(pg, new LostAfterCommit());

        var upload = () => UploadAsAsync(OwnerId, "Crypt", Png(), Service(rows));

        (await upload.Should().ThrowAsync<InvalidOperationException>()).WithMessage("connection lost");
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
        _store.Calls.Should().Equal("save");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(199)]
    public async Task A_lost_commit_that_is_tried_again_counts_as_saved(int before)
    {
        await MapWorld.LibraryAsync(pg, OwnerId, before);
        var rows = new Intercepted(pg, new LostOnceAfterCommit());

        (await UploadAsAsync(OwnerId, "Crypt", Png(), Service(rows))).Should().BeNull();

        var all = await MapWorld.LibraryRowsAsync(pg);
        all.Should().HaveCount(before + 1);
        all[^1].ImageKey.Should().Be(_store.Saved.Single().ImageKey);
        _store.Calls.Should().Equal("save");
    }

    [Fact]
    public async Task A_failed_removal_after_a_refusal_changes_no_answer_and_names_nothing()
    {
        _store.OnSave = () => GoneAsync(OwnerId);
        _store.FailDelete = true;

        (await UploadAsAsync(OwnerId, "Secret lair", Png())).Should().Be(MapService.NotAllowed);

        var key = _store.Saved.Single().ImageKey;
        _log.Lines.Should().ContainSingle().Which.Should()
            .NotContain("Secret lair").And.NotContain(key.ToString("N")).And.NotContain(key.ToString());
    }

    [Fact]
    public async Task Delete_removes_the_row_first_and_then_the_pictures()
    {
        var map = (await MapWorld.LibraryAsync(pg)).Single();
        var image = new MapImageRef(OwnerId, map.ImageKey);
        _store.Put(image, DateTimeOffset.UtcNow);
        var rowsAtRemoval = -1;
        _store.OnDelete = async _ => rowsAtRemoval = (await MapWorld.LibraryRowsAsync(pg)).Count;

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().DeleteAsync(OwnerId, map.Id, Ct)).Should().BeTrue();

        rowsAtRemoval.Should().Be(0);
        _store.Deleted.Should().Equal(image);
        _store.DeleteCouldBeCancelled.Should().BeFalse();
    }

    [Fact]
    public async Task Delete_answers_true_when_only_the_store_fails()
    {
        var map = (await MapWorld.LibraryAsync(pg)).Single();
        _store.FailDelete = true;

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().DeleteAsync(OwnerId, map.Id, Ct)).Should().BeTrue();

        (await MapWorld.LibraryRowsAsync(pg)).Should().BeEmpty();
        _log.Lines.Should().ContainSingle().Which.Should()
            .NotContain(map.ImageKey.ToString("N")).And.NotContain(map.ImageKey.ToString());
    }

    [Fact]
    public async Task A_refused_delete_leaves_the_store_alone()
    {
        var map = (await MapWorld.LibraryAsync(pg)).Single();

        using (pg.Session.RunAsUser(CoDmId))
        {
            (await Service().DeleteAsync(CoDmId, map.Id, Ct)).Should().BeFalse();
            (await Service().DeleteAsync(OwnerId, map.Id, Ct)).Should().BeFalse();
        }
        using (pg.Session.RunAsUser(OwnerId, readOnly: true))
        {
            var delete = () => Service().DeleteAsync(OwnerId, map.Id, Ct);
            await delete.Should().ThrowExactlyAsync<LookOnlyException>();
        }

        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
        _store.Calls.Should().BeEmpty();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StorageConfigured_is_the_stores_answer(bool configured)
    {
        _store.IsConfigured = configured;

        Service().StorageConfigured.Should().Be(configured);
    }
}
