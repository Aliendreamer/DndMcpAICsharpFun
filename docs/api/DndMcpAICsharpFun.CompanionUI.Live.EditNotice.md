# <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice"></a> Class EditNotice

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The one rule for "someone else changed what I hold". Unsaved edits are never replaced: the page shows a notice and the
user decides. The page's own save is never a notice.

```csharp
public static class EditNotice
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EditNotice](DndMcpAICsharpFun.CompanionUI.Live.EditNotice.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_BastionText"></a> BastionText

```csharp
public const string BastionText = "This Bastion changed while you were editing. Load the new version to save."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_HeroText"></a> HeroText

```csharp
public const string HeroText = "This hero changed while you were editing. Saving replaces the newer values."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_HistoryText"></a> HistoryText

```csharp
public const string HistoryText = "This entry changed while you were editing, so nothing was saved."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_KeepLabel"></a> KeepLabel

```csharp
public const string KeepLabel = "Keep editing"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_LoadLabel"></a> LoadLabel

```csharp
public const string LoadLabel = "Load the new version"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_BastionAction_System_Boolean_System_Boolean_System_Boolean_"></a> BastionAction\(bool, bool, bool\)

The Bastion page's rule. With edits open a newer version (or a forced read) is a notice and nothing else is a change;
without edits every read is applied, because settings and linked heroes change what the page shows without touching
the Bastion's own version.

```csharp
public static LiveEditAction BastionAction(bool editing, bool versionChanged, bool force)
```

#### Parameters

`editing` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`versionChanged` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`force` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [LiveEditAction](DndMcpAICsharpFun.CompanionUI.Live.LiveEditAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_Changed_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> Changed\(long?, long?\)

True when the database holds a version other than the one the page holds. Nothing found is no change.

```csharp
public static bool Changed(long? newest, long? held)
```

#### Parameters

`newest` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`held` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_Decide_System_Boolean_System_Boolean_System_Boolean_"></a> Decide\(bool, bool, bool\)

Nothing changed, or the page is saving (a save's own echo): ignore. Edits open: notify. Otherwise reload.
<code class="paramref">changed</code> compares the newest snapshot id (hero) or the version (Bastion) with the one the page holds.

```csharp
public static LiveEditAction Decide(bool editing, bool saving, bool changed)
```

#### Parameters

`editing` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`saving` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`changed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [LiveEditAction](DndMcpAICsharpFun.CompanionUI.Live.LiveEditAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EditNotice_NewerAfterOpen_System_Nullable_System_Int64__System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> NewerAfterOpen\(long?, long?, long?\)

Once an editor has finished opening: the newest version the page knows of (the hero it holds, or a notice raised while
it opened), when that is not the one the editor copied. Null when the editor is up to date.

```csharp
public static long? NewerAfterOpen(long? baseId, long? heroNewest, long? noticeNewest)
```

#### Parameters

`baseId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`heroNewest` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`noticeNewest` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

