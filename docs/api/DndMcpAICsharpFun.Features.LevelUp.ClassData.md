# <a id="DndMcpAICsharpFun_Features_LevelUp_ClassData"></a> Class ClassData

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A class entity's fields plus its progression-table rows, for one edition.

```csharp
public sealed record ClassData : IEquatable<ClassData>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ClassData](DndMcpAICsharpFun.Features.LevelUp.ClassData.md)

#### Implements

[IEquatable<ClassData\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassData__ctor_System_String_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_LevelUp_ProgressionRow__"></a> ClassData\(string, DndVersion, ClassFields, IReadOnlyList<ProgressionRow\>\)

A class entity's fields plus its progression-table rows, for one edition.

```csharp
public ClassData(string Name, DndVersion Edition, ClassFields Fields, IReadOnlyList<ProgressionRow> Table)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Fields` [ClassFields](DndMcpAICsharpFun.Domain.Entities.Fields.ClassFields.md)

`Table` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ProgressionRow](DndMcpAICsharpFun.Features.LevelUp.ProgressionRow.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassData_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassData_Fields"></a> Fields

```csharp
public ClassFields Fields { get; init; }
```

#### Property Value

 [ClassFields](DndMcpAICsharpFun.Domain.Entities.Fields.ClassFields.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassData_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassData_Table"></a> Table

```csharp
public IReadOnlyList<ProgressionRow> Table { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ProgressionRow](DndMcpAICsharpFun.Features.LevelUp.ProgressionRow.md)\>

