# <a id="DndMcpAICsharpFun_Domain_ItemWeightRow"></a> Class ItemWeightRow

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

The weight of one item name of one book: the only source of weights at run time. <code>Pounds</code> null: the book has
the item and nobody knows its weight. Book data like `StructuredTable`: no row-level security.

```csharp
public sealed class ItemWeightRow
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ItemWeightRow](DndMcpAICsharpFun.Domain.ItemWeightRow.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_ItemWeightRow_Edition"></a> Edition

```csharp
public string Edition { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ItemWeightRow_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_ItemWeightRow_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ItemWeightRow_Origin"></a> Origin

```csharp
public ItemWeightOrigin? Origin { get; set; }
```

#### Property Value

 [ItemWeightOrigin](DndMcpAICsharpFun.Domain.Entities.ItemWeightOrigin.md)?

### <a id="DndMcpAICsharpFun_Domain_ItemWeightRow_Pounds"></a> Pounds

```csharp
public decimal? Pounds { get; set; }
```

#### Property Value

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

### <a id="DndMcpAICsharpFun_Domain_ItemWeightRow_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

