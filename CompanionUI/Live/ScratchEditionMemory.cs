using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The rules edition the user last picked on the scratchpad dice box; kept for the circuit, so leaving the page and
/// coming back shows the same one. Nothing is stored in the database.</summary>
public sealed class ScratchEditionMemory
{
    public DndVersion Edition { get; set; } = DndVersion.Edition2014;

    /// <summary>The page tab last open (Dice or Encounter), kept for the circuit.</summary>
    public ScratchTab Tab { get; set; } = ScratchTab.Dice;
}

/// <summary>The two tabs of the Encounter builder page.</summary>
public enum ScratchTab
{
    Dice,
    Encounter
}
