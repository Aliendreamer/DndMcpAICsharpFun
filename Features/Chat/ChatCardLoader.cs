using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Loads the cards for the entries an answer shows. A slow or failing lookup costs the cards, never the answer:
/// it gives an empty result and a warning. Only the caller cancelling throws.
/// </summary>
public sealed class ChatCardLoader(IEntityRetrievalService entities, ILogger<ChatCardLoader> logger)
{
    /// <summary>How long to wait for the lookup before giving up.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(5);

    public async Task<IReadOnlyDictionary<string, EntryCard>> LoadAsync(IReadOnlyCollection<string> ids, CancellationToken ct)
    {
        var cards = new Dictionary<string, EntryCard>(StringComparer.Ordinal);
        if (ids.Count == 0) return cards;
        ct.ThrowIfCancellationRequested();

        IReadOnlyDictionary<string, EntityFullResult> found;
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(Timeout);
        try
        {
            // WaitAsync keeps the limit even when the service ignores its token.
            found = await entities.GetByIdsAsync([.. ids.Distinct(StringComparer.Ordinal)], limit.Token).WaitAsync(limit.Token);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Loading chat cards failed for {Ids}", string.Join(',', ids));
            return cards;
        }

        foreach (var (id, result) in found)
        {
            try
            {
                if (EntryCardBuilder.Build(result.Envelope) is { } card) cards[id] = card;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Building the chat card failed for {Id}", id);
            }
        }
        return cards;
    }
}