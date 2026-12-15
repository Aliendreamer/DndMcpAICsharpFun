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
    public const string BastionText = "This Bastion changed while you were editing. Load the new version to save.";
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

    public void Raise(long newer) => _newer = newer;

    public void KeepEditing() => _dismissedFor = _newer;

    public void Clear()
    {
        _newer = null;
        _dismissedFor = null;
    }
}
