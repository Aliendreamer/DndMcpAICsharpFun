# <a id="DndMcpAICsharpFun_Domain_StartingEquipmentRow"></a> Class StartingEquipmentRow

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

What a class or background of a book gives a new hero. Book data like `StructuredTable`: no
row-level security.

```csharp
public sealed class StartingEquipmentRow
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingEquipmentRow](DndMcpAICsharpFun.Domain.StartingEquipmentRow.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_StartingEquipmentRow_Edition"></a> Edition

```csharp
public string Edition { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_StartingEquipmentRow_EntityType"></a> EntityType

Class or Background.

```csharp
public EntityType EntityType { get; set; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

### <a id="DndMcpAICsharpFun_Domain_StartingEquipmentRow_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_StartingEquipmentRow_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_StartingEquipmentRow_PackageJson"></a> PackageJson

A `CanonicalStartingEquipment`.

```csharp
public string PackageJson { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_StartingEquipmentRow_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

