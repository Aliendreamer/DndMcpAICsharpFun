using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Combat.Live;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>Who is shown as online, and when the pages are told.</summary>
public sealed class CampaignPresenceTests
{
    private const long Campaign = 7;
    private const long User = 3;

    private readonly LiveConnections _connections = new();
    private readonly RecordingAnnouncer _live = new();
    private readonly FakeTimeProvider _clock = new();
    private readonly CampaignPresence _presence;

    public CampaignPresenceTests() =>
        _presence = new CampaignPresence(_connections, _live, _clock, NullLogger<CampaignPresence>.Instance);

    private void Open(string id, ViewInfo? view = null)
    {
        var connection = new LiveConnection(id, User, isAdmin: false, () => { }, view);
        _connections.Add(connection);
        connection.TryAddCampaign(Campaign, LiveConnections.MaxCampaignsPerConnection);
        _presence.Arrived(Campaign, User);
    }

    private void Close(string id)
    {
        _connections.Remove(id);
        _presence.Gone(Campaign, User);
    }

    private int Told => _live.Items.Count(i => i == (Campaign, CampaignPart.Attendance, 0));

    [Fact]
    public void A_reload_says_nothing_and_someone_who_stays_away_is_announced_once_after_the_wait()
    {
        Open("a");
        Told.Should().Be(1, "someone came");

        Close("a");
        _presence.Online(Campaign).Should().Equal([User], "a page that loads during the wait must not show them as gone");
        _clock.Advance(CampaignPresence.Grace - TimeSpan.FromSeconds(1));
        Open("b");
        _clock.Advance(CampaignPresence.Grace);
        Told.Should().Be(1, "a reload within the wait is no news");

        // The wait starts again with each departure.
        Close("b");
        _clock.Advance(CampaignPresence.Grace - TimeSpan.FromSeconds(1));
        Open("c");
        Close("c");
        _clock.Advance(CampaignPresence.Grace - TimeSpan.FromSeconds(1));
        Told.Should().Be(1);
        _clock.Advance(TimeSpan.FromSeconds(1));
        _presence.Gone(Campaign, User);
        _clock.Advance(CampaignPresence.Grace);
        Told.Should().Be(2, "gone for good, told once");
        _presence.Online(Campaign).Should().BeEmpty();

        Open("d");
        Told.Should().Be(3, "coming back afterwards is news again");
    }

    [Fact]
    public void Closing_one_of_two_tabs_keeps_the_person_online()
    {
        Open("a");
        Open("b");

        Close("a");
        _clock.Advance(CampaignPresence.Grace);

        _presence.Online(Campaign).Should().Equal(User);
        Told.Should().Be(1);
    }

    [Fact]
    public void A_view_as_connection_is_never_online()
    {
        var view = new ViewInfo(AdminId: 1, ViewId: 2, DateTimeOffset.MaxValue);
        Open("view", view);

        _presence.Online(Campaign).Should().BeEmpty();
        Told.Should().Be(0);

        // Nor does it keep the person online after they left.
        Open("a");
        Close("a");
        _clock.Advance(CampaignPresence.Grace);
        Told.Should().Be(2);
    }
}