using System.Runtime.Serialization;
using System.Text.Json;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// Tells the two ways a fight's journal can fail to recover apart. Stored data that cannot be deserialized (an unknown
/// event version, a broken payload) will never read, so the fight starts again from its rows. Anything else (a dropped
/// connection, a timeout, an open circuit breaker) says nothing about the data: the journal stays as it is.
/// </summary>
public static class JournalFailure
{
    /// <summary>True when the failure, or anything it wraps, is a serialization or JSON error.</summary>
    public static bool IsUnreadableData(Exception? failure)
    {
        switch (failure)
        {
            case null:
                return false;
            case SerializationException or JsonException:
                return true;
            case AggregateException aggregate:
                return aggregate.InnerExceptions.Any(IsUnreadableData);
            default:
                return IsUnreadableData(failure.InnerException);
        }
    }
}