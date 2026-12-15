namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>
/// Keeps an older read from overwriting a newer one. Take a ticket before reading and ask <see cref="Accept"/> after: a
/// read that started later wins, however the two finish. <see cref="Supersede"/> is for a change the page itself just
/// saved: every read that started before it is stale. Used on a page's single dispatcher, so no lock is needed.
/// </summary>
public sealed class LatestRead
{
    private long _issued;
    private long _applied;

    public long Begin() => ++_issued;

    public bool Accept(long ticket)
    {
        if (ticket <= _applied) return false;
        _applied = ticket;
        return true;
    }

    public void Supersede() => _applied = ++_issued;
}
