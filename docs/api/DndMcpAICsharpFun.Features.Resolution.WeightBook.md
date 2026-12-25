# <a id="DndMcpAICsharpFun_Features_Resolution_WeightBook"></a> Class WeightBook

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Every weight the books give, by item name and edition.

```csharp
public sealed class WeightBook
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WeightBook](DndMcpAICsharpFun.Features.Resolution.WeightBook.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_WeightBook__ctor_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_ItemWeightRow__"></a> WeightBook\(IEnumerable<ItemWeightRow\>\)

```csharp
public WeightBook(IEnumerable<ItemWeightRow> rows)
```

#### Parameters

`rows` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[ItemWeightRow](DndMcpAICsharpFun.Domain.ItemWeightRow.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_WeightBook_Of_System_String_DndMcpAICsharpFun_Domain_DndVersion_"></a> Of\(string, DndVersion\)

The name in the edition; only when the edition has no such item, in the other one; else the plain item
of "Name +N" the same way. Null: not known.

```csharp
public decimal? Of(string name, DndVersion edition)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

