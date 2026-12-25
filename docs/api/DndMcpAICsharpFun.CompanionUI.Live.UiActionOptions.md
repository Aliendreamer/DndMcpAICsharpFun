# <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions"></a> Class UiActionOptions

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What one kind of save says and does around the work. The component decides what is logged and how.

```csharp
public sealed record UiActionOptions : IEquatable<UiActionOptions>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UiActionOptions](DndMcpAICsharpFun.CompanionUI.Live.UiActionOptions.md)

#### Implements

[IEquatable<UiActionOptions\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions__ctor_System_Func_System_Exception_System_String__System_Action_System_Exception__"></a> UiActionOptions\(Func<Exception, string\>, Action<Exception\>\)

What one kind of save says and does around the work. The component decides what is logged and how.

```csharp
public UiActionOptions(Func<Exception, string> FailureText, Action<Exception> LogFailure)
```

#### Parameters

`FailureText` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[Exception](https://learn.microsoft.com/dotnet/api/system.exception), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

`LogFailure` [Action](https://learn.microsoft.com/dotnet/api/system.action\-1)<[Exception](https://learn.microsoft.com/dotnet/api/system.exception)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions__ctor_System_String_System_Action_System_Exception__"></a> UiActionOptions\(string, Action<Exception\>\)

The same text for every failure.

```csharp
public UiActionOptions(string failureText, Action<Exception> logFailure)
```

#### Parameters

`failureText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`logFailure` [Action](https://learn.microsoft.com/dotnet/api/system.action\-1)<[Exception](https://learn.microsoft.com/dotnet/api/system.exception)\>

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions_After"></a> After

Runs still locked, after a save, a refusal and a failure alike: usually the page reads that part again.

```csharp
public Func<Task>? After { get; init; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions_Done"></a> Done

The line shown after a save; none by default.

```csharp
public string? Done { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions_FailureText"></a> FailureText

```csharp
public Func<Exception, string> FailureText { get; init; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[Exception](https://learn.microsoft.com/dotnet/api/system.exception), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions_IsReadOnly"></a> IsReadOnly

True while an admin is viewing: a refusal then counts as look-only.

```csharp
public Func<bool>? IsReadOnly { get; init; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions_LogFailure"></a> LogFailure

```csharp
public Action<Exception> LogFailure { get; init; }
```

#### Property Value

 [Action](https://learn.microsoft.com/dotnet/api/system.action\-1)<[Exception](https://learn.microsoft.com/dotnet/api/system.exception)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_UiActionOptions_OnLookOnly"></a> OnLookOnly

A change was refused while an admin is only looking; without it the message is the look-only line.

```csharp
public Func<Task>? OnLookOnly { get; init; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>?

