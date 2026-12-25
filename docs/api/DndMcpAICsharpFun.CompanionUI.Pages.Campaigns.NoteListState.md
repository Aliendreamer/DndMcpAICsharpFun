# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_NoteListState"></a> Class NoteListState

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The notes the campaign page shows: what was read, plus the note being edited when it is no longer there (deleted in
another tab). When the edit stops, a note that was only kept for the edit leaves the list.

```csharp
public sealed class NoteListState
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NoteListState](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.NoteListState.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_NoteListState_Notes"></a> Notes

```csharp
public List<Note> Notes { get; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Note](DndMcpAICsharpFun.Domain.Note.md)\>

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_NoteListState_Read_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Note__DndMcpAICsharpFun_Domain_Note_"></a> Read\(IReadOnlyList<Note\>, Note?\)

```csharp
public void Read(IReadOnlyList<Note> fresh, Note? editing)
```

#### Parameters

`fresh` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Note](DndMcpAICsharpFun.Domain.Note.md)\>

`editing` [Note](DndMcpAICsharpFun.Domain.Note.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_NoteListState_StopEditing"></a> StopEditing\(\)

```csharp
public void StopEditing()
```

