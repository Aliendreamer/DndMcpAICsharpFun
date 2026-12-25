# <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages"></a> Class EncounterPages

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The user's saved encounters one page at a time, narrowed by a search text and an environment: what "My encounters" and
the campaign's picker share. A read that started later wins, however the two finish.

```csharp
public sealed class EncounterPages : IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterPages](DndMcpAICsharpFun.CompanionUI.Live.EncounterPages.md)

#### Implements

[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages__ctor_System_Func_System_String_System_String_System_Int32_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Encounters_EncounterPage___System_Action_System_Exception__"></a> EncounterPages\(Func<string, string, int, Task<EncounterPage\>\>, Action<Exception\>\)

The user's saved encounters one page at a time, narrowed by a search text and an environment: what "My encounters" and
the campaign's picker share. A read that started later wins, however the two finish.

```csharp
public EncounterPages(Func<string, string, int, Task<EncounterPage>> read, Action<Exception> failed)
```

#### Parameters

`read` [Func](https://learn.microsoft.com/dotnet/api/system.func\-4)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterPage](DndMcpAICsharpFun.Features.Encounters.EncounterPage.md)\>\>

`failed` [Action](https://learn.microsoft.com/dotnet/api/system.action\-1)<[Exception](https://learn.microsoft.com/dotnet/api/system.exception)\>

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_CanNext"></a> CanNext

```csharp
public bool CanNext { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_CanPrevious"></a> CanPrevious

```csharp
public bool CanPrevious { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_Environment"></a> Environment

The chosen environment; empty is any.

```csharp
public string Environment { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_HasSearch"></a> HasSearch

```csharp
public bool HasSearch { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_Items"></a> Items

```csharp
public IReadOnlyList<SavedEncounterView> Items { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SavedEncounterView](DndMcpAICsharpFun.Features.Encounters.SavedEncounterView.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_Loaded"></a> Loaded

```csharp
public bool Loaded { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_Range"></a> Range

```csharp
public string Range { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_ReadFailed"></a> ReadFailed

```csharp
public bool ReadFailed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_Search"></a> Search

```csharp
public string Search { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_ShowBar"></a> ShowBar

False only for a user who has saved nothing yet. Changed by a finished read, never by typing: clearing a search that
found nothing must not take the box away under the cursor.

```csharp
public bool ShowBar { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_Total"></a> Total

```csharp
public int Total { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_LoadAsync"></a> LoadAsync\(\)

```csharp
public Task LoadAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_NextAsync"></a> NextAsync\(\)

```csharp
public Task NextAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_PickEnvironmentAsync_System_String_"></a> PickEnvironmentAsync\(string\)

```csharp
public Task PickEnvironmentAsync(string environment)
```

#### Parameters

`environment` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_PreviousAsync"></a> PreviousAsync\(\)

```csharp
public Task PreviousAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPages_SearchAsync_System_String_"></a> SearchAsync\(string?\)

Typing narrows the list from the first page, after a short pause so each key is not a query.

```csharp
public Task SearchAsync(string? text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

