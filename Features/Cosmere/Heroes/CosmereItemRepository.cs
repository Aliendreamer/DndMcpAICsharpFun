using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>
/// Items and money that come to a Cosmere hero from someone else: the Owner's or a Co-DM's gift, and what another hero of
/// the campaign hands over. Checked database functions decide who may, change only the equipment or the money, and write
/// the campaign's log. A secret item is revealed by <see cref="HeroGiftRepository.RevealAsync"/>, as in a D&amp;D campaign.
/// </summary>
public sealed class CosmereItemRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <param name="item">Arrives carried and not worn; a secret one is seen by the hero's owner and the DMs only, and so
    /// is its line in the log.</param>
    public Task<GiftResult> GiveAsync(long heroId, CosmereItem item, CancellationToken ct) => RunAsync(
        heroId, heroId, GiftResult.Given, GiftResult.NotAllowed,
        db => db.Database.SqlQuery<string>(
            $"""SELECT app_cosmere_give({heroId}, {JsonSerializer.Serialize(item)}::jsonb) AS "Value" """), ct);

    /// <param name="seen">The giver's version the page showed; only that one is acted on.</param>
    /// <param name="item">The line as that version shows it.</param>
    public Task<HandOverResult> HandOverAsync(long giver, long taker, long seen, CosmereItem item, int quantity, CancellationToken ct) =>
        RunAsync(giver, taker, HandOverResult.Given, HandOverResult.NotAllowed,
            db => db.Database.SqlQuery<string>(
                $"""
                 SELECT app_cosmere_hand_over({giver}, {taker}, {seen}, {JsonSerializer.Serialize(item)}::jsonb, {quantity}) AS "Value"
                 """), ct);

    public Task<HandOverResult> HandOverMoneyAsync(long giver, long taker, decimal amount, CancellationToken ct) =>
        RunAsync(giver, taker, HandOverResult.Given, HandOverResult.NotAllowed,
            db => db.Database.SqlQuery<string>(
                $"""SELECT app_cosmere_hand_over_money({giver}, {taker}, {amount}) AS "Value" """), ct);

    /// <summary>Asks the function in one transaction, kept only when it answers <paramref name="given"/>.</summary>
    private async Task<T> RunAsync<T>(
        long from, long to, T given, T notAllowed, Func<AppDbContext, IQueryable<string>> ask, CancellationToken ct) where T : struct, Enum
    {
        await using var read = await dbf.CreateDbContextAsync(ct);
        if (await read.CosmereHeroes.Where(h => h.Id == from).Select(h => h.CampaignId).FirstOrDefaultAsync(ct) is not { } campaign)
            return notAllowed;

        var answer = notAllowed;
        var written = await _write.RunOnceInTransactionAsync(async db =>
        {
            answer = Enum.Parse<T>(await ask(db).SingleAsync(ct));
            return answer.Equals(given) ? Change.Done(true) : Change.Nothing<bool>();
        }, _ =>
        [
            .. new[] { from, to }.Distinct().Select(hero => LiveSignal.Campaign(campaign, CampaignPart.Party, hero)),
            LiveSignal.Campaign(campaign, CampaignPart.Log),
        ], ct);
        return written is Saved<bool> or NothingToChange ? answer : notAllowed;
    }
}