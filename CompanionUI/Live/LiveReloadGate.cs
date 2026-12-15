namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>
/// Holds a live reload back while something the user is doing would be disturbed by it (a busy write, an open review, a
/// typed field), and says when it may run. The reload then runs once, when the page is free.
/// </summary>
public sealed class LiveReloadGate
{
    public bool Pending { get; private set; }

    /// <summary>True when the reload may run now; otherwise it waits.</summary>
    public bool Request(bool blocked)
    {
        if (blocked)
        {
            Pending = true;
            return false;
        }
        Pending = false;
        return true;
    }

    /// <summary>True once, when a reload waited and the page is free now.</summary>
    public bool TakePending(bool blocked)
    {
        if (!Pending || blocked) return false;
        Pending = false;
        return true;
    }

    /// <summary>A reload made meanwhile took what was waiting.</summary>
    public void Clear() => Pending = false;
}
