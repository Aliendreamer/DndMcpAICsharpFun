using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Gifts;

/// <summary>
/// One hero hands an item or coins to another of the campaign. A checked database function decides who may, moves it and
/// writes the log entry; the app adds the rule for worn and attuned items and tells open pages. A look-only session throws
/// <c>LookOnlyException</c>.
/// </summary>
public sealed class HeroHandOverRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <param name="seen">The giver's version the page showed; only that one is acted on.</param>
    /// <param name="line">The equipment line as that version shows it.</param>
    /// <param name="copies">Which copies of a charged item go, 0 for the first of the name among the secret, or among
    /// the open, items; as many as <paramref name="quantity"/>. Null: the last ones.</param>
    public async Task<HandOverResult> GiveItemAsync(
        long giver, long taker, long seen, EquipmentLine line, int quantity, CancellationToken ct,
        IReadOnlyList<int>? copies = null)
    {
        await using var read = await dbf.CreateDbContextAsync(ct);
        var version = await read.HeroSnapshots.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == seen && s.HeroId == giver, ct);
        if (version is null) return HandOverResult.NotAllowed;

        var positions = copies?.ToArray();
        return await GiveAsync(giver, taker, async db =>
        {
            var answer = await AskAsync(db.Database.SqlQuery<string>(
                $"""
                 SELECT app_hero_hand_over_item({giver}, {taker}, {seen}, {line.Name}, {line.Carried},
                     {line.Weight}::numeric, {line.Secret}, {quantity}, {positions}::integer[]) AS "Value"
                 """), ct);
            // The rule speaks only after the database said yes, so who may not give from this hero learns nothing about
            // what it wears. A refusal here rolls the move back.
            if (answer != HandOverResult.Given) return answer;
            if (version.Sheet.Unreadable) return HandOverResult.Unreadable;
            if (HandOverRules.Refusal(version.Sheet, line, quantity) is { } held) return held;
            // The database checks only that the receiver's sheet is JSON with a list. One the app can't read would
            // swallow the item.
            var theirs = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == taker)
                .OrderByDescending(s => s.CreatedAt).FirstOrDefaultAsync(ct);
            return theirs is { Sheet.Unreadable: false } ? HandOverResult.Given : HandOverResult.CannotTake;
        }, ct);
    }

    public Task<HandOverResult> GiveCoinsAsync(long giver, long taker, Coin coin, int amount, CancellationToken ct) =>
        GiveAsync(giver, taker, db => AskAsync(db.Database.SqlQuery<string>(
            $"""SELECT app_hero_hand_over_coins({giver}, {taker}, {coin.ToString()}, {amount}) AS "Value" """), ct), ct);

    private static async Task<HandOverResult> AskAsync(IQueryable<string> answer, CancellationToken ct) =>
        Enum.Parse<HandOverResult>(await answer.SingleAsync(ct));

    /// <summary>Runs the move in one transaction, kept only when it is <see cref="HandOverResult.Given"/>.</summary>
    private async Task<HandOverResult> GiveAsync(
        long giver, long taker, Func<AppDbContext, Task<HandOverResult>> move, CancellationToken ct)
    {
        await using var read = await dbf.CreateDbContextAsync(ct);
        var campaign = await read.Heroes.AsNoTracking().Where(h => h.Id == giver)
            .Select(h => h.CampaignId).FirstOrDefaultAsync(ct);
        if (campaign is not { } campaignId) return HandOverResult.NotAllowed;

        var refused = HandOverResult.NotAllowed;
        var written = await _write.RunOnceInTransactionAsync(async db =>
        {
            refused = await move(db);
            return refused == HandOverResult.Given ? Change.Done(true) : Change.Nothing<bool>();
        }, _ =>
        [
            LiveSignal.Campaign(campaignId, CampaignPart.Party, giver),
            LiveSignal.Campaign(campaignId, CampaignPart.Party, taker),
            LiveSignal.Campaign(campaignId, CampaignPart.Log),
        ], ct);

        return written switch
        {
            Saved<bool> => HandOverResult.Given,
            NothingToChange => refused,
            _ => HandOverResult.NotAllowed,
        };
    }
}