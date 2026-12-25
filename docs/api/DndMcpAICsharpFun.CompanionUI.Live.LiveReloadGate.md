# <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadGate"></a> Class LiveReloadGate

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Holds a live reload back while something the user is doing would be disturbed by it (a busy write, an open review, a
typed field), and says when it may run. The reload then runs once, when the page is free.

```csharp
public sealed class LiveReloadGate
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveReloadGate](DndMcpAICsharpFun.CompanionUI.Live.LiveReloadGate.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadGate_Pending"></a> Pending

```csharp
public bool Pending { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadGate_Clear"></a> Clear\(\)

A reload made meanwhile took what was waiting.

```csharp
public void Clear()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadGate_Request_System_Boolean_"></a> Request\(bool\)

True when the reload may run now; otherwise it waits.

```csharp
public bool Request(bool blocked)
```

#### Parameters

`blocked` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadGate_TakePending_System_Boolean_"></a> TakePending\(bool\)

True once, when a reload waited and the page is free now.

```csharp
public bool TakePending(bool blocked)
```

#### Parameters

`blocked` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

