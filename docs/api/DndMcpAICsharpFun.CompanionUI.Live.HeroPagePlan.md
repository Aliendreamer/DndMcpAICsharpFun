# <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroPagePlan"></a> Struct HeroPagePlan

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What a hero page reads again. A Party change counts when it names this hero (or no hero). Now is the current state
alone; a Reload reads it too.

```csharp
public readonly record struct HeroPagePlan : IEquatable<HeroPagePlan>
```

#### Implements

[IEquatable<HeroPagePlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroPagePlan__ctor_System_Boolean_System_Boolean_System_Boolean_"></a> HeroPagePlan\(bool, bool, bool\)

What a hero page reads again. A Party change counts when it names this hero (or no hero). Now is the current state
alone; a Reload reads it too.

```csharp
public HeroPagePlan(bool Access, bool Reload, bool Now = false)
```

#### Parameters

`Access` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reload` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Now` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroPagePlan_Access"></a> Access

```csharp
public bool Access { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroPagePlan_Now"></a> Now

```csharp
public bool Now { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroPagePlan_Reload"></a> Reload

```csharp
public bool Reload { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroPagePlan_For_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_System_Int64_"></a> For\(LiveChange, long\)

```csharp
public static HeroPagePlan For(LiveChange change, long heroId)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [HeroPagePlan](DndMcpAICsharpFun.CompanionUI.Live.HeroPagePlan.md)

