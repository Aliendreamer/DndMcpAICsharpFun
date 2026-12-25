# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTable"></a> Class CanonicalTable

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A first-class relational table (named columns + rows of typed cells). <code class="paramref">HandAdded</code> marks one a
person typed; it is kept when the file is written again.

```csharp
public sealed record CanonicalTable : IEquatable<CanonicalTable>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)

#### Implements

[IEquatable<CanonicalTable\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTable__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalTableRow__System_Nullable_System_Boolean__"></a> CanonicalTable\(string, string, IReadOnlyList<string\>, IReadOnlyList<CanonicalTableRow\>, bool?\)

A first-class relational table (named columns + rows of typed cells). <code class="paramref">HandAdded</code> marks one a
person typed; it is kept when the file is written again.

```csharp
public CanonicalTable(string Id, string Name, IReadOnlyList<string> Columns, IReadOnlyList<CanonicalTableRow> Rows, bool? HandAdded = null)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Columns` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Rows` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTableRow](DndMcpAICsharpFun.Domain.Entities.CanonicalTableRow.md)\>

`HandAdded` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTable_Columns"></a> Columns

```csharp
public IReadOnlyList<string> Columns { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTable_HandAdded"></a> HandAdded

```csharp
[JsonPropertyName("_handAdded")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public bool? HandAdded { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTable_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTable_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTable_Rows"></a> Rows

```csharp
public IReadOnlyList<CanonicalTableRow> Rows { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTableRow](DndMcpAICsharpFun.Domain.Entities.CanonicalTableRow.md)\>

