using System.Runtime.Serialization;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

public sealed class JournalFailureTests
{
    [Fact]
    public void Only_data_that_cannot_be_deserialized_is_unreadable_not_a_failed_read()
    {
        JournalFailure.IsUnreadableData(new SerializationException("unknown manifest")).Should().BeTrue();
        JournalFailure.IsUnreadableData(new JsonException("broken")).Should().BeTrue();

        var wrapped = new InvalidOperationException("replay failed", new SerializationException("x", new TypeLoadException()));
        JournalFailure.IsUnreadableData(wrapped).Should().BeTrue();
        JournalFailure.IsUnreadableData(new AggregateException(new TimeoutException(), new JsonException())).Should().BeTrue();

        JournalFailure.IsUnreadableData(new TimeoutException()).Should().BeFalse();
        JournalFailure.IsUnreadableData(new InvalidOperationException("circuit open", new IOException("connection dropped"))).Should().BeFalse();
        JournalFailure.IsUnreadableData(null).Should().BeFalse();
    }
}