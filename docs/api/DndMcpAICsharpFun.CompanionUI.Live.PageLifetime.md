# <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime"></a> Class PageLifetime

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Whether a page still listens and may navigate. "Leaving": the user chose to go (Leave, Delete, Move), so the echo of
their own action shows nothing. "Disposed": the page was left, so a read that finishes late must not move the user
off the page they opened since.

```csharp
public sealed class PageLifetime
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PageLifetime](DndMcpAICsharpFun.CompanionUI.Live.PageLifetime.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime_Disposed"></a> Disposed

```csharp
public bool Disposed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime_IgnoresLive"></a> IgnoresLive

```csharp
public bool IgnoresLive { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime_Leaving"></a> Leaving

```csharp
public bool Leaving { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime_MayNavigate"></a> MayNavigate

```csharp
public bool MayNavigate { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime_BeginLeaving"></a> BeginLeaving\(\)

```csharp
public void BeginLeaving()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime_MarkDisposed"></a> MarkDisposed\(\)

```csharp
public void MarkDisposed()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PageLifetime_StopLeaving"></a> StopLeaving\(\)

The action failed or a new item loaded: the page listens again. A disposed page stays dead.

```csharp
public void StopLeaving()
```

