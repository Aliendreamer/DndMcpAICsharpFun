# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment"></a> Class CanonicalStartingEquipment

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

What a class or background of a book file's <code>startingEquipment</code> gives a new hero.

```csharp
public sealed record CanonicalStartingEquipment : IEquatable<CanonicalStartingEquipment>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)

#### Implements

[IEquatable<CanonicalStartingEquipment\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment__ctor_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PackageChoice__DndMcpAICsharpFun_Domain_Entities_StartingGold_"></a> CanonicalStartingEquipment\(string, IReadOnlyList<PackageChoice\>, StartingGold?\)

What a class or background of a book file's <code>startingEquipment</code> gives a new hero.

```csharp
public CanonicalStartingEquipment(string EntityId, IReadOnlyList<PackageChoice> Choices, StartingGold? Gold = null)
```

#### Parameters

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Choices` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageChoice](DndMcpAICsharpFun.Domain.Entities.PackageChoice.md)\>

`Gold` [StartingGold](DndMcpAICsharpFun.Domain.Entities.StartingGold.md)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment_Choices"></a> Choices

```csharp
public IReadOnlyList<PackageChoice> Choices { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageChoice](DndMcpAICsharpFun.Domain.Entities.PackageChoice.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment_Gold"></a> Gold

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public StartingGold? Gold { get; init; }
```

#### Property Value

 [StartingGold](DndMcpAICsharpFun.Domain.Entities.StartingGold.md)?

