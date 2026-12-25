# <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts"></a> Struct ProjectionCounts

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

Counts from projecting a book's canonical file into the structured rule tables.

```csharp
public readonly record struct ProjectionCounts : IEquatable<ProjectionCounts>
```

#### Implements

[IEquatable<ProjectionCounts\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts__ctor_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_"></a> ProjectionCounts\(int, int, int, int, int, int\)

Counts from projecting a book's canonical file into the structured rule tables.

```csharp
public ProjectionCounts(int Tables, int Rows, int ChoiceSets, int FeatureUses, int ItemWeights, int StartingEquipment)
```

#### Parameters

`Tables` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Rows` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ChoiceSets` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`FeatureUses` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ItemWeights` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`StartingEquipment` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts_ChoiceSets"></a> ChoiceSets

```csharp
public int ChoiceSets { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts_FeatureUses"></a> FeatureUses

```csharp
public int FeatureUses { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts_ItemWeights"></a> ItemWeights

```csharp
public int ItemWeights { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts_Rows"></a> Rows

```csharp
public int Rows { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts_StartingEquipment"></a> StartingEquipment

```csharp
public int StartingEquipment { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_ProjectionCounts_Tables"></a> Tables

```csharp
public int Tables { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

