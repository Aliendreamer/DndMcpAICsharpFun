# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightEnded"></a> Class FightEnded

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record FightEnded : IEquatable<FightEnded>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightEnded](DndMcpAICsharpFun.Features.Combat.Live.FightEnded.md)

#### Implements

[IEquatable<FightEnded\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightEnded__ctor_DndMcpAICsharpFun_Features_Combat_Live_FightRefusal_System_Collections_Generic_IReadOnlyList_System_String__"></a> FightEnded\(FightRefusal, IReadOnlyList<string\>\)

```csharp
public FightEnded(FightRefusal Refusal, IReadOnlyList<string> NotSaved)
```

#### Parameters

`Refusal` [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

`NotSaved` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightEnded_NotSaved"></a> NotSaved

```csharp
public IReadOnlyList<string> NotSaved { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightEnded_Refusal"></a> Refusal

```csharp
public FightRefusal Refusal { get; init; }
```

#### Property Value

 [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

