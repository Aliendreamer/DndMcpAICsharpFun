# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight"></a> Class CanonicalItemWeight

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

One weight of a book file's <code>itemWeights</code>, for an item whose entry has none.

```csharp
public sealed record CanonicalItemWeight : IEquatable<CanonicalItemWeight>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalItemWeight](DndMcpAICsharpFun.Domain.Entities.CanonicalItemWeight.md)

#### Implements

[IEquatable<CanonicalItemWeight\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight__ctor_System_String_System_Decimal_DndMcpAICsharpFun_Domain_Entities_ItemWeightOrigin_System_String_System_String_"></a> CanonicalItemWeight\(string, decimal, ItemWeightOrigin, string?, string?\)

One weight of a book file's <code>itemWeights</code>, for an item whose entry has none.

```csharp
public CanonicalItemWeight(string EntityId, decimal Pounds, ItemWeightOrigin Origin, string? Sentence = null, string? Note = null)
```

#### Parameters

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Pounds` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

`Origin` [ItemWeightOrigin](DndMcpAICsharpFun.Domain.Entities.ItemWeightOrigin.md)

`Sentence` [string](https://learn.microsoft.com/dotnet/api/system.string)?

Origin BookText: the sentence of the book that says it.

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight_Note"></a> Note

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight_Origin"></a> Origin

```csharp
public ItemWeightOrigin Origin { get; init; }
```

#### Property Value

 [ItemWeightOrigin](DndMcpAICsharpFun.Domain.Entities.ItemWeightOrigin.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight_Pounds"></a> Pounds

```csharp
[JsonRequired]
public decimal Pounds { get; init; }
```

#### Property Value

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalItemWeight_Sentence"></a> Sentence

Origin BookText: the sentence of the book that says it.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Sentence { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

