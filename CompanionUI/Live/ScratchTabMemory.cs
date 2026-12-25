namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What the Encounter builder keeps for the circuit, so leaving the page and coming back shows the same.
/// Nothing is stored in the database.</summary>
public sealed class ScratchTabMemory
{
    /// <summary>The page tab last open (Build or My encounters), kept for the circuit.</summary>
    public ScratchTab Tab { get; set; } = ScratchTab.Build;
}

/// <summary>The two tabs of the Encounter builder page: the encounter being built, then the saved encounters.</summary>
public enum ScratchTab
{
    Build,
    Library
}