# <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroAccessDecision"></a> Struct HeroAccessDecision

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public readonly record struct HeroAccessDecision : IEquatable<HeroAccessDecision>
```

#### Implements

[IEquatable<HeroAccessDecision\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroAccessDecision__ctor_DndMcpAICsharpFun_CompanionUI_Live_HeroAccessAction_System_String_System_Boolean_"></a> HeroAccessDecision\(HeroAccessAction, string?, bool\)

```csharp
public HeroAccessDecision(HeroAccessAction Action, string? Target = null, bool ForceLoad = false)
```

#### Parameters

`Action` [HeroAccessAction](DndMcpAICsharpFun.CompanionUI.Live.HeroAccessAction.md)

`Target` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ForceLoad` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroAccessDecision_Action"></a> Action

```csharp
public HeroAccessAction Action { get; init; }
```

#### Property Value

 [HeroAccessAction](DndMcpAICsharpFun.CompanionUI.Live.HeroAccessAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroAccessDecision_ForceLoad"></a> ForceLoad

```csharp
public bool ForceLoad { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroAccessDecision_Target"></a> Target

```csharp
public string? Target { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

