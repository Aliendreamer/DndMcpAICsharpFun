using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The rules edition the user last picked on the scratchpad dice box; kept for the circuit, so leaving the page and
/// coming back shows the same one. Nothing is stored in the database.</summary>
public sealed class ScratchEditionMemory
{
    public DndVersion Edition { get; set; } = DndVersion.Edition2014;

    /// <summary>The page tab last open (Build or My encounters), kept for the circuit.</summary>
    public ScratchTab Tab { get; set; } = ScratchTab.Build;
}

/// <summary>The two tabs of the Encounter builder page: dice and the encounter being built, then the saved encounters.</summary>
public enum ScratchTab
{
    Build,
    Library
}
