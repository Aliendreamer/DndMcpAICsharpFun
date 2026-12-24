using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class AttendanceRulesTests
{
    [Fact]
    public void Who_is_asked_and_who_has_an_avatar_and_a_dot()
    {
        (CampaignRole Role, AttendanceState? State, JoinOffer Offer, bool InLine)[] rows =
        [
            (CampaignRole.Player, null, JoinOffer.Ask, true),
            (CampaignRole.Player, AttendanceState.NotToday, JoinOffer.JoinAgain, true),
            (CampaignRole.Player, AttendanceState.Left, JoinOffer.JoinAgain, true),
            (CampaignRole.Player, AttendanceState.TakenOut, JoinOffer.TakenOut, true),
            (CampaignRole.Player, AttendanceState.Joined, JoinOffer.Change, true),
            (CampaignRole.CoDm, null, JoinOffer.Ask, false),
            (CampaignRole.CoDm, AttendanceState.Joined, JoinOffer.None, true),
            (CampaignRole.Owner, AttendanceState.TakenOut, JoinOffer.PutSelfIn, true),
            (CampaignRole.Owner, AttendanceState.Left, JoinOffer.JoinAgain, false),
            (CampaignRole.Viewer, null, JoinOffer.None, false),
        ];
        (AttendanceState? State, bool Online, AttendanceDot Dot)[] dots =
        [
            (AttendanceState.Joined, true, AttendanceDot.Online),
            (AttendanceState.Joined, false, AttendanceDot.Offline),
            (AttendanceState.NotToday, true, AttendanceDot.None),
            (null, true, AttendanceDot.None),
        ];

        using (new AssertionScope())
        {
            foreach (var row in rows)
            {
                var why = $"{row.Role} {row.State}";
                AttendanceRules.Offer(row.Role, row.State).Should().Be(row.Offer, why);
                AttendanceRules.InLine(row.Role, row.State).Should().Be(row.InLine, why);
            }

            foreach (var row in dots)
                AttendanceRules.Dot(row.State, row.Online).Should().Be(row.Dot, $"{row.State} online {row.Online}");
        }
    }

    [Fact]
    public void An_avatar_takes_the_whole_first_letter_and_one_of_the_colours()
    {
        (string Name, string Letter)[] rows =
        [
            ("mira", "M"),
            (" émile", "É"),
            ("e\u0301mile", "E\u0301"), // a letter and its accent are one letter
            ("\U0001F409 Drake", "\U0001F409"), // never half of a surrogate pair
            ("", "?"),
        ];

        using (new AssertionScope())
        {
            foreach (var row in rows) AttendanceRules.Letter(row.Name).Should().Be(row.Letter, row.Name);
            foreach (var id in new[] { 0L, 7L, long.MaxValue, -1L })
                AttendanceRules.Colour(id).Should().BeInRange(0, AttendanceRules.Colours - 1);
        }
    }
}