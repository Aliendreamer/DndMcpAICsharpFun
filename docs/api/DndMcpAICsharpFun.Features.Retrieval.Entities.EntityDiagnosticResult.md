# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult"></a> Class EntityDiagnosticResult

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EntityDiagnosticResult : IEquatable<EntityDiagnosticResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityDiagnosticResult.md)

#### Implements

[IEquatable<EntityDiagnosticResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_System_String_System_String_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__System_String_System_Text_Json_JsonElement_System_Single_System_String_"></a> EntityDiagnosticResult\(string, EntityType, string, string, string, int?, IReadOnlyList<string\>, string, JsonElement, float, string\)

```csharp
public EntityDiagnosticResult(string Id, EntityType Type, string Name, string SourceBook, string Edition, int? Page, IReadOnlyList<string> SettingTags, string PointId, JsonElement Fields, float Score, string Authority = "")
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`SettingTags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`PointId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`Score` [float](https://learn.microsoft.com/dotnet/api/system.single)

`Authority` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Authority"></a> Authority

```csharp
public string Authority { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Edition"></a> Edition

```csharp
public string Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Fields"></a> Fields

```csharp
public JsonElement Fields { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Page"></a> Page

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_PointId"></a> PointId

```csharp
public string PointId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Score"></a> Score

```csharp
public float Score { get; init; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_SettingTags"></a> SettingTags

```csharp
public IReadOnlyList<string> SettingTags { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityDiagnosticResult_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

