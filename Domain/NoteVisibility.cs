namespace DndMcpAICsharpFun.Domain;

/// <summary>Who in the campaign can read a note: only its author, the DMs (Owner and Co-DMs), or every member.</summary>
public enum NoteVisibility { Private, Dms, Everyone }