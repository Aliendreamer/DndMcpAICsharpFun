using System.Runtime.Serialization;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

public sealed class JournalFailureTests
{
    [Fact]
    public void Data_that_cannot_be_deserialized_is_unreadable()
    {
        JournalFailure.IsUnreadableData(new SerializationException("unknown manifest")).Should().BeTrue();
        JournalFailure.IsUnreadableData(new JsonException("broken")).Should().BeTrue();
    }

    [Fact]
    public void A_serialization_error_inside_a_wrapper_is_still_unreadable()
    {
        var wrapped = new InvalidOperationException("replay failed", new SerializationException("x", new TypeLoadException()));
        JournalFailure.IsUnreadableData(wrapped).Should().BeTrue();
        JournalFailure.IsUnreadableData(new AggregateException(new TimeoutException(), new JsonException())).Should().BeTrue();
    }

    [Fact]
    public void A_failed_read_says_nothing_about_the_data()
    {
        JournalFailure.IsUnreadableData(new TimeoutException()).Should().BeFalse();
        JournalFailure.IsUnreadableData(new InvalidOperationException("circuit open", new IOException("connection dropped"))).Should().BeFalse();
        JournalFailure.IsUnreadableData(null).Should().BeFalse();
    }
}