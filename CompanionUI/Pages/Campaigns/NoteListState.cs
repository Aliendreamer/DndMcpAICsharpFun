using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// The notes the campaign page shows: what was read, plus the note being edited when it is no longer there (deleted in
/// another tab). When the edit stops, a note that was only kept for the edit leaves the list.
/// </summary>
public sealed class NoteListState
{
    private List<Note> _read = [];

    public List<Note> Notes { get; private set; } = [];

    public void Read(IReadOnlyList<Note> fresh, Note? editing)
    {
        _read = fresh.ToList();
        Notes = CampaignDetailModel.KeepEditedNote(fresh, editing);
    }

    public void StopEditing() => Notes = _read.ToList();
}
