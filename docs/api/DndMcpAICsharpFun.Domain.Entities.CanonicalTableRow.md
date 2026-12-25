# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTableRow"></a> Class CanonicalTableRow

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CanonicalTableRow : IEquatable<CanonicalTableRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalTableRow](DndMcpAICsharpFun.Domain.Entities.CanonicalTableRow.md)

#### Implements

[IEquatable<CanonicalTableRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTableRow__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalCell__"></a> CanonicalTableRow\(IReadOnlyList<CanonicalCell\>\)

```csharp
public CanonicalTableRow(IReadOnlyList<CanonicalCell> Cells)
```

#### Parameters

`Cells` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalCell](DndMcpAICsharpFun.Domain.Entities.CanonicalCell.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTableRow_Cells"></a> Cells

```csharp
public IReadOnlyList<CanonicalCell> Cells { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalCell](DndMcpAICsharpFun.Domain.Entities.CanonicalCell.md)\>

