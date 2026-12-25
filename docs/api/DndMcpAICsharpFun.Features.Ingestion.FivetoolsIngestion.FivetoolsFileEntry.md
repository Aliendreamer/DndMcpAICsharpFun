# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsFileEntry"></a> Class FivetoolsFileEntry

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record FivetoolsFileEntry : IEquatable<FivetoolsFileEntry>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsFileEntry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsFileEntry.md)

#### Implements

[IEquatable<FivetoolsFileEntry\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsFileEntry__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_"></a> FivetoolsFileEntry\(string, EntityType, string\)

```csharp
public FivetoolsFileEntry(string RelativePath, EntityType EntityType, string JsonArrayKey)
```

#### Parameters

`RelativePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`EntityType` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`JsonArrayKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsFileEntry_EntityType"></a> EntityType

```csharp
public EntityType EntityType { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsFileEntry_JsonArrayKey"></a> JsonArrayKey

```csharp
public string JsonArrayKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsFileEntry_RelativePath"></a> RelativePath

```csharp
public string RelativePath { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

