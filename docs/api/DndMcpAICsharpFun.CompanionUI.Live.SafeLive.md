# <a id="DndMcpAICsharpFun_CompanionUI_Live_SafeLive"></a> Class SafeLive

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Runs something a button or a live read starts outside the live queue: a failure is logged and never reaches the circuit.

```csharp
public static class SafeLive
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SafeLive](DndMcpAICsharpFun.CompanionUI.Live.SafeLive.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SafeLive_LoadNewFailedText"></a> LoadNewFailedText

```csharp
public const string LoadNewFailedText = "The new version couldn't be loaded. Your edits are still here. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SafeLive_ReviewFailedText"></a> ReviewFailedText

```csharp
public const string ReviewFailedText = "The review couldn't be made. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SafeLive_SaveFailedText"></a> SaveFailedText

```csharp
public const string SaveFailedText = "The hero couldn't be saved. Your edits are still here. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SafeLive_TryAsync_System_Func_System_Threading_Tasks_Task__Microsoft_Extensions_Logging_ILogger_System_String_"></a> TryAsync\(Func<Task\>, ILogger, string\)

True when the action ran to the end. The exception text goes to the log only.

```csharp
public static Task<bool> TryAsync(Func<Task> action, ILogger logger, string what)
```

#### Parameters

`action` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

`what` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

