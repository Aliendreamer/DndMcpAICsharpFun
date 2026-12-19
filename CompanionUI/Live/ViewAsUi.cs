using System.Globalization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The fixed texts of the look-only view: the banner, the user's notice and the recent-views reason.</summary>
public static class ViewAsUi
{
    private const string NoticeDateFormat = "d MMM yyyy";

    public static string BannerText(string username) => $"Viewing as {username} — look only";

    public static string NoticeText(DateTimeOffset at) =>
        $"An admin viewed your account (look only) on {at.ToString(NoticeDateFormat, CultureInfo.InvariantCulture)}";

    public static string ReasonText(ViewEndReason? reason) => reason switch
    {
        ViewEndReason.Exit => "Exit",
        ViewEndReason.TimeLimit => "time limit",
        ViewEndReason.AdminInactive => "admin signed out",
        ViewEndReason.Ended => "ended",
        _ => "open",
    };
}
