# <a id="DndMcpAICsharpFun_Features_Encounters_PartyEntry"></a> Class PartyEntry

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A picked hero with the page-only switches that matter for the fight (never saved to the hero).

```csharp
public sealed record PartyEntry : IEquatable<PartyEntry>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)

#### Implements

[IEquatable<PartyEntry\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyEntry__ctor_DndMcpAICsharpFun_Features_Encounters_PartyHero_System_Boolean_System_String_"></a> PartyEntry\(PartyHero, bool, string?\)

A picked hero with the page-only switches that matter for the fight (never saved to the hero).

```csharp
public PartyEntry(PartyHero Hero, bool Blessed = false, string? Concentrating = null)
```

#### Parameters

`Hero` [PartyHero](DndMcpAICsharpFun.Features.Encounters.PartyHero.md)

`Blessed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Concentrating` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyEntry_Blessed"></a> Blessed

```csharp
public bool Blessed { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyEntry_Concentrating"></a> Concentrating

```csharp
public string? Concentrating { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyEntry_Hero"></a> Hero

```csharp
public PartyHero Hero { get; init; }
```

#### Property Value

 [PartyHero](DndMcpAICsharpFun.Features.Encounters.PartyHero.md)

