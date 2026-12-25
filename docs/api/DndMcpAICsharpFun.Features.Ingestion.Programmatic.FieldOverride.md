# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride"></a> Class FieldOverride

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

A hand-correction of one field. <code class="paramref">Extracted</code> is the extractor's value the admin saw.

```csharp
public sealed record FieldOverride : IEquatable<FieldOverride>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)

#### Implements

[IEquatable<FieldOverride\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride__ctor_System_String_System_String_System_Text_Json_JsonElement_System_Nullable_System_Text_Json_JsonElement__System_String_System_DateTimeOffset_System_Boolean_"></a> FieldOverride\(string, string, JsonElement, JsonElement?, string, DateTimeOffset, bool\)

A hand-correction of one field. <code class="paramref">Extracted</code> is the extractor's value the admin saw.

```csharp
public FieldOverride(string EntityId, string Field, JsonElement Value, JsonElement? Extracted, string Reason, DateTimeOffset At, bool ExtractedAbsent = false)
```

#### Parameters

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Field` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Value` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`Extracted` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`At` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ExtractedAbsent` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_At"></a> At

```csharp
public DateTimeOffset At { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_Extracted"></a> Extracted

```csharp
public JsonElement? Extracted { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_ExtractedAbsent"></a> ExtractedAbsent

```csharp
public bool ExtractedAbsent { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_Field"></a> Field

```csharp
public string Field { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_Reason"></a> Reason

```csharp
public string Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_Value"></a> Value

```csharp
public JsonElement Value { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

