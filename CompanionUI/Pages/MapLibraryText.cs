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

    /// <summary>The file's name without its ending, as long as a map's name may be.</summary>
    public static string NameFromFile(string fileName)
    {
        var name = Path.GetFileNameWithoutExtension(fileName).Trim();
        return name.Length > MapLibraryRepository.NameMax ? name[..MapLibraryRepository.NameMax] : name;
    }
}
