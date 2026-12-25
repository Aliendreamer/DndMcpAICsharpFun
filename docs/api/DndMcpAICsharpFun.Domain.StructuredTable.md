# <a id="DndMcpAICsharpFun_Domain_StructuredTable"></a> Class StructuredTable

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A named table extracted from a D&amp;D source book (e.g. "Dragonborn Draconic Ancestry").
ColumnsJson holds the column header array as a JSON string.

```csharp
public sealed class StructuredTable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StructuredTable](DndMcpAICsharpFun.Domain.StructuredTable.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_StructuredTable_CanonicalId"></a> CanonicalId

```csharp
public string CanonicalId { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_StructuredTable_ColumnsJson"></a> ColumnsJson

JSON array of column header strings.

```csharp
public string ColumnsJson { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_StructuredTable_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_StructuredTable_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_StructuredTable_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

