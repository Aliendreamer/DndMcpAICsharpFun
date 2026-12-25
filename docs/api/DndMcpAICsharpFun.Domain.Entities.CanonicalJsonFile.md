# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile"></a> Class CanonicalJsonFile

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CanonicalJsonFile : IEquatable<CanonicalJsonFile>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalJsonFile](DndMcpAICsharpFun.Domain.Entities.CanonicalJsonFile.md)

#### Implements

[IEquatable<CanonicalJsonFile\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_CanonicalBookMetadata_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalTable__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceSet__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable__"></a> CanonicalJsonFile\(string, CanonicalBookMetadata, IReadOnlyList<EntityEnvelope\>, IReadOnlyList<CanonicalTable\>, IReadOnlyList<CanonicalChoiceSet\>, IReadOnlyList<CanonicalFeatureUse\>, IReadOnlyList<CanonicalItemWeight\>, IReadOnlyList<CanonicalStartingEquipment\>, IReadOnlyList<CanonicalMagicItemGuide\>, IReadOnlyList<CanonicalTreasureTable\>\)

```csharp
public CanonicalJsonFile(string SchemaVersion, CanonicalBookMetadata Book, IReadOnlyList<EntityEnvelope> Entities, IReadOnlyList<CanonicalTable> Tables = null, IReadOnlyList<CanonicalChoiceSet> ChoiceSets = null, IReadOnlyList<CanonicalFeatureUse> FeatureUses = null, IReadOnlyList<CanonicalItemWeight> ItemWeights = null, IReadOnlyList<CanonicalStartingEquipment> StartingEquipment = null, IReadOnlyList<CanonicalMagicItemGuide> MagicItemGuide = null, IReadOnlyList<CanonicalTreasureTable> TreasureTables = null)
```

#### Parameters

`SchemaVersion` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Book` [CanonicalBookMetadata](DndMcpAICsharpFun.Domain.Entities.CanonicalBookMetadata.md)

`Entities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`Tables` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)\>

`ChoiceSets` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalChoiceSet](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceSet.md)\>

`FeatureUses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalFeatureUse](DndMcpAICsharpFun.Domain.Entities.CanonicalFeatureUse.md)\>

`ItemWeights` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalItemWeight](DndMcpAICsharpFun.Domain.Entities.CanonicalItemWeight.md)\>

`StartingEquipment` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)\>

`MagicItemGuide` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalMagicItemGuide](DndMcpAICsharpFun.Domain.Entities.CanonicalMagicItemGuide.md)\>

`TreasureTables` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTreasureTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTreasureTable.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_Book"></a> Book

```csharp
public CanonicalBookMetadata Book { get; init; }
```

#### Property Value

 [CanonicalBookMetadata](DndMcpAICsharpFun.Domain.Entities.CanonicalBookMetadata.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_ChoiceSets"></a> ChoiceSets

```csharp
public IReadOnlyList<CanonicalChoiceSet> ChoiceSets { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalChoiceSet](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceSet.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_Entities"></a> Entities

```csharp
public IReadOnlyList<EntityEnvelope> Entities { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_FeatureUses"></a> FeatureUses

Not written when empty (see <code>CanonicalJson.WriteOptions</code>).

```csharp
public IReadOnlyList<CanonicalFeatureUse> FeatureUses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalFeatureUse](DndMcpAICsharpFun.Domain.Entities.CanonicalFeatureUse.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_ItemWeights"></a> ItemWeights

Not written when empty, like `FeatureUses`.

```csharp
public IReadOnlyList<CanonicalItemWeight> ItemWeights { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalItemWeight](DndMcpAICsharpFun.Domain.Entities.CanonicalItemWeight.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_MagicItemGuide"></a> MagicItemGuide

Not written when empty, like `FeatureUses`.

```csharp
public IReadOnlyList<CanonicalMagicItemGuide> MagicItemGuide { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalMagicItemGuide](DndMcpAICsharpFun.Domain.Entities.CanonicalMagicItemGuide.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_SchemaVersion"></a> SchemaVersion

```csharp
public string SchemaVersion { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_StartingEquipment"></a> StartingEquipment

Not written when empty, like `FeatureUses`.

```csharp
public IReadOnlyList<CanonicalStartingEquipment> StartingEquipment { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_Tables"></a> Tables

```csharp
public IReadOnlyList<CanonicalTable> Tables { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_TreasureTables"></a> TreasureTables

Not written when empty, like `FeatureUses`.

```csharp
public IReadOnlyList<CanonicalTreasureTable> TreasureTables { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTreasureTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTreasureTable.md)\>

