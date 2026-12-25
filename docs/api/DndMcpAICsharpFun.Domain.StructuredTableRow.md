# <a id="DndMcpAICsharpFun_Domain_StructuredTableRow"></a> Class StructuredTableRow

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One row in a `StructuredTable`. RowIndex is 0-based.
CellsJson holds the cell values as a JSON array of strings.

```csharp
public sealed class StructuredTableRow
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StructuredTableRow](DndMcpAICsharpFun.Domain.StructuredTableRow.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_StructuredTableRow_CellsJson"></a> CellsJson

JSON array of cell values (parallel to the parent table's columns).

```csharp
public string CellsJson { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_StructuredTableRow_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_StructuredTableRow_RowIndex"></a> RowIndex

```csharp
public int RowIndex { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_StructuredTableRow_TableId"></a> TableId

```csharp
public long TableId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

