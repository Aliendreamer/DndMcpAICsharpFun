# <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNoticeState"></a> Class EditNoticeState

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The notice on a page with edits open. It shows once a newer version is found; "Keep editing" hides it until a version
newer than the one it was hidden for arrives; loading the new version clears it.

```csharp
public sealed class EditNoticeState
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EditNoticeState](DndMcpAICsharpFun.CompanionUI.Live.EditNoticeState.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNoticeState_Newest"></a> Newest

The newest version the notice was raised for, or null.

```csharp
public long? Newest { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNoticeState_Visible"></a> Visible

```csharp
public bool Visible { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNoticeState_AfterSave_System_Boolean_System_Boolean_System_Nullable_System_Int64__"></a> AfterSave\(bool, bool, long?\)

A save finished. A saved version clears the notice. A refused save keeps it; one refused as stale shows it again
(even after "Keep editing"), because the user must still be able to load the new version.

```csharp
public void AfterSave(bool saved, bool stale, long? newestKnown)
```

#### Parameters

`saved` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`stale` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`newestKnown` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNoticeState_Clear"></a> Clear\(\)

```csharp
public void Clear()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNoticeState_KeepEditing"></a> KeepEditing\(\)

```csharp
public void KeepEditing()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNoticeState_Raise_System_Int64_"></a> Raise\(long\)

```csharp
public void Raise(long newer)
```

#### Parameters

`newer` [long](https://learn.microsoft.com/dotnet/api/system.int64)

