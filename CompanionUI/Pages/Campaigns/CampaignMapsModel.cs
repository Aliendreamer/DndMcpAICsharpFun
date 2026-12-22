using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Maps;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>The decisions and words of a campaign's Maps page, kept out of the markup.</summary>
public sealed class CampaignMapsModel(CampaignAccessInfo initial)
{
    public const string NoMapsUploadText = "No maps yet. Upload the first one.";
    public const string NoMapsText = "No maps yet.";
    public const string NothingShownText = "The DM has not shown a map yet.";
    public const string NoStorageText = "Maps are not available: the picture storage is not set up.";
    public const string NoFileText = "Choose a picture first.";
    public const string ReadFileFailedText = "The file couldn't be read. Try again.";
    public const string UploadingText = "Uploading…";
    public const string ChangeRefusedText = "That change wasn't saved. The map may be gone, or you can't change it any more.";
    public const string DeleteConfirmText = "Delete this map for good?";

    private readonly LatestRead _accessReads = new();
    private CampaignAccessInfo _access = initial;

    public long BeginAccessRead() => _accessReads.Begin();

    /// <summary>Takes an access answer read after <see cref="BeginAccessRead"/>, unless a newer one came first.</summary>
    public void TryUpdate(CampaignAccessInfo fresh, long ticket)
    {
        if (_accessReads.Accept(ticket)) _access = fresh;
    }

    public bool CanWrite => CampaignPermissions.CanWriteMaps(_access.Viewer, _access.IsArchived);

    /// <summary>The Owner and Co-DMs read hidden maps, in an archived campaign too.</summary>
    public bool ReadsHidden => CampaignPermissions.CanReadMap(_access.Viewer, shown: false);

    public bool ArchivedNotice => _access.IsArchived;

    public string EmptyText(bool canUpload) =>
        !ReadsHidden ? NothingShownText : CanWrite && canUpload ? NoMapsUploadText : NoMapsText;

    /// <summary>The file's name without its ending, as long as a map's name may be.</summary>
    public static string NameFromFile(string fileName)
    {
        var name = Path.GetFileNameWithoutExtension(fileName).Trim();
        return name.Length > MapRepository.NameMax ? name[..MapRepository.NameMax] : name;
    }

    /// <summary>
    /// What a tick will do, shown before it is saved so that the next read can put a box back: a map on the table is shown,
    /// a hidden one is not on the table, and one map lies there.
    /// </summary>
    public static void ShowSwitch(IReadOnlyList<CampaignMap> maps, long mapId, bool onTableBox, bool value)
    {
        foreach (var map in maps)
        {
            if (map.Id != mapId)
            {
                if (onTableBox && value) map.OnTable = false;
                continue;
            }

            if (onTableBox)
            {
                map.OnTable = value;
                map.ShownToPlayers |= value;
            }
            else
            {
                map.ShownToPlayers = value;
                map.OnTable &= value;
            }
        }
    }
}
