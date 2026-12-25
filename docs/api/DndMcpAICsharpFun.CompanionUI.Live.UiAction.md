# <a id="DndMcpAICsharpFun_CompanionUI_Live_UiAction"></a> Class UiAction

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The steps of a button that saves, one per component and area: a second press does nothing while the first runs, and the
message is the one of the last action. A cancellation or a closed browser passes through after unlocking.

```csharp
public sealed class UiAction
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiAction_Busy"></a> Busy

```csharp
public bool Busy { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiAction_Failed"></a> Failed

`Message` is a refusal or a failure, not the line of a save.

```csharp
public bool Failed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiAction_Message"></a> Message

```csharp
public string? Message { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiAction_Clear"></a> Clear\(\)

Removes the message, never the lock.

```csharp
public void Clear()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiAction_RunAsync_System_Func_System_Threading_Tasks_Task_System_String___DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions_"></a> RunAsync\(Func<Task<string?\>\>, UiActionOptions\)

<code class="paramref">work</code> returns null when it saved, else the sentence to show. True only when it saved.

```csharp
public Task<bool> RunAsync(Func<Task<string?>> work, UiActionOptions options)
```

#### Parameters

`work` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>\>

`options` [UiActionOptions](DndMcpAICsharpFun.CompanionUI.Live.UiActionOptions.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

