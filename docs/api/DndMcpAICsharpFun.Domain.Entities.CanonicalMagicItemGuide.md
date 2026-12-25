# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide"></a> Class CanonicalMagicItemGuide

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of a book file's <code>magicItemGuide</code>: how many magic items a hero of these levels starts with.

```csharp
public sealed record CanonicalMagicItemGuide : IEquatable<CanonicalMagicItemGuide>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalMagicItemGuide](DndMcpAICsharpFun.Domain.Entities.CanonicalMagicItemGuide.md)

#### Implements

[IEquatable<CanonicalMagicItemGuide\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide__ctor_System_String_System_Int32_System_Int32_System_Nullable_DndMcpAICsharpFun_Domain_Entities_MagicCampaign__System_Int32_System_Int32_System_Int32_System_Int32_"></a> CanonicalMagicItemGuide\(string, int, int, MagicCampaign?, int, int, int, int\)

One row of a book file's <code>magicItemGuide</code>: how many magic items a hero of these levels starts with.

```csharp
public CanonicalMagicItemGuide(string EntityId, int FromLevel, int ToLevel, MagicCampaign? Campaign = null, int Common = 0, int Uncommon = 0, int Rare = 0, int VeryRare = 0)
```

#### Parameters

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

The entry of the book that prints the table.

`FromLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ToLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Campaign` [MagicCampaign](DndMcpAICsharpFun.Domain.Entities.MagicCampaign.md)?

`Common` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Uncommon` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Rare` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`VeryRare` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_Campaign"></a> Campaign

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public MagicCampaign? Campaign { get; init; }
```

#### Property Value

 [MagicCampaign](DndMcpAICsharpFun.Domain.Entities.MagicCampaign.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_Common"></a> Common

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Common { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_EntityId"></a> EntityId

The entry of the book that prints the table.

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_FromLevel"></a> FromLevel

```csharp
public int FromLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_Rare"></a> Rare

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Rare { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_ToLevel"></a> ToLevel

```csharp
public int ToLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_Uncommon"></a> Uncommon

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Uncommon { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalMagicItemGuide_VeryRare"></a> VeryRare

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int VeryRare { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

