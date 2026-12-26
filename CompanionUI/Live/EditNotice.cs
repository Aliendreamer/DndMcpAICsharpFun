namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What a page does with a live change to the hero or Bastion it holds.</summary>
public enum LiveEditAction { Ignore, Reload, Notify }

/// <summary>
/// The one rule for "someone else changed what I hold". Unsaved edits are never replaced: the page shows a notice and the
/// user decides. The page's own save is never a notice.
/// </summary>
public static class EditNotice
{
    public const string HeroText = "This hero changed while you were editing. Saving replaces the newer values.";
    public const string CorrectionText = "This hero changed while you were correcting it. Load the new version to save.";
    public const string BastionText = "This Bastion changed while you were editing. Load the new version to save.";
    public const string HistoryText = "This entry changed while you were editing, so nothing was saved.";
    public const string LoadLabel = "Load the new version";
    public const string KeepLabel = "Keep editing";

    /// <summary>
    /// Nothing changed, or the page is saving (a save's own echo): ignore. Edits open: notify. Otherwise reload.
    /// <paramref name="changed"/> compares the newest snapshot id (hero) or the version (Bastion) with the one the page holds.
    /// </summary>
    public static LiveEditAction Decide(bool editing, bool saving, bool changed)
    {
        if (!changed || saving) return LiveEditAction.Ignore;
        return editing ? LiveEditAction.Notify : LiveEditAction.Reload;
    }

    /// <summary>True when the database holds a version other than the one the page holds. Nothing found is no change.</summary>
    public static bool Changed(long? newest, long? held) => newest is not null && newest != held;

    /// <summary>
    /// The Bastion page's rule. With edits open a newer version (or a forced read) is a notice and nothing else is a change;
    /// without edits every read is applied, because settings and linked heroes change what the page shows without touching
    /// the Bastion's own version.
    /// </summary>
    public static LiveEditAction BastionAction(bool editing, bool versionChanged, bool force) =>
        !editing ? LiveEditAction.Reload : versionChanged || force ? LiveEditAction.Notify : LiveEditAction.Ignore;

    /// <summary>
    /// Once an editor has finished opening: the newest version the page knows of (the hero it holds, or a notice raised while
    /// it opened), when that is not the one the editor copied. Null when the editor is up to date.
    /// </summary>
    public static long? NewerAfterOpen(long? baseId, long? heroNewest, long? noticeNewest)
    {
        var known = heroNewest is { } h && noticeNewest is { } n ? Math.Max(h, n) : heroNewest ?? noticeNewest;
        return Changed(known, baseId) ? known : null;
    }
}

/// <summary>
/// The notice on a page with edits open. It shows once a newer version is found; "Keep editing" hides it until a version
/// newer than the one it was hidden for arrives; loading the new version clears it.
/// </summary>
public sealed class EditNoticeState
{
    private long? _newer;
    private long? _dismissedFor;

    public bool Visible => _newer is not null && _newer != _dismissedFor;

    /// <summary>The newest version the notice was raised for, or null.</summary>
    public long? Newest => _newer;

    public void Raise(long newer) => _newer = newer;

    /// <summary>
    /// A save finished. A saved version clears the notice. A refused save keeps it; one refused as stale shows it again
    /// (even after "Keep editing"), because the user must still be able to load the new version.
    /// </summary>
    public void AfterSave(bool saved, bool stale, long? newestKnown)
    {
        if (saved)
        {
            Clear();
            return;
        }
        if (!stale) return;
        var newer = newestKnown ?? _newer;
        if (newer is null) return;
        _newer = newer;
        _dismissedFor = null;
    }

    public void KeepEditing() => _dismissedFor = _newer;

    public void Clear()
    {
        _newer = null;
        _dismissedFor = null;
    }
}
