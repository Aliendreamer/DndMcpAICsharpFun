using DndMcpAICsharpFun.Features.Maps;

namespace DndMcpAICsharpFun.CompanionUI.Pages;

/// <summary>The words of the map library page, kept out of the markup.</summary>
public static class MapLibraryText
{
    public const string NoMapsUploadText = "No maps yet. Upload the first one.";
    public const string NoMapsText = "No maps yet.";
    public const string NoFileText = "Choose a picture first.";
    public const string ReadFileFailedText = "The file couldn't be read. Try again.";
    public const string UploadingText = "Uploading…";
    public const string ChangeRefusedText = "That change wasn't saved. The map may be gone.";
    public const string DeleteConfirmText = "Delete this map for good?";
    public const string UnusedText = "Not in a campaign yet";

    /// <summary>How many pictures one press on "Upload" takes.</summary>
    public const int MaxAtOnce = 50;

    public const string TooManyFilesText = "Choose at most 50 pictures at a time.";

    public static string NamedAfterFilesText(int files) => $"{files} pictures: each map is named after its file.";

    public static string ProgressText(int at, int of) => $"Uploading {at} of {of}…";

    public static string AddedText(int added, int of) => $"{added} of {of} maps added.";

    /// <summary>What became of several pictures: how many are in, and each refused file under its reason.</summary>
    public static string NotAllAddedText(int of, IReadOnlyList<(string File, string Reason)> refused) =>
        $"{AddedText(of - refused.Count, of)} Not added: " + string.Join(" ", refused.GroupBy(r => r.Reason)
            .Select(g => $"{string.Join(", ", g.Select(r => r.File))} ({g.Key})"));

    public static string UsedInText(IReadOnlyList<MapUse> uses) =>
        uses.Count == 0 ? UnusedText : $"Used in: {Names(uses)}";

    /// <summary>The question before a deletion: a used map also leaves its campaigns.</summary>
    public static string DeleteQuestion(IReadOnlyList<MapUse> uses) =>
        uses.Count == 0 ? DeleteConfirmText : $"{DeleteConfirmText} It also leaves: {Names(uses)}.";

    private static string Names(IReadOnlyList<MapUse> uses) => string.Join(", ", uses.Select(u => u.CampaignName));

    /// <summary>The file's name without its ending, as long as a map's name may be.</summary>
    public static string NameFromFile(string fileName)
    {
        var name = Path.GetFileNameWithoutExtension(fileName).Trim();
        return name.Length > MapLibraryRepository.NameMax ? name[..MapLibraryRepository.NameMax] : name;
    }
}