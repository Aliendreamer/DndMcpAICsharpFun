# <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions"></a> Class EntityIngestionOptions

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Entities](DndMcpAICsharpFun.Features.Ingestion.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class EntityIngestionOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions_CanonicalDirectory"></a> CanonicalDirectory

```csharp
public string CanonicalDirectory { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions_FivetoolsDirectory"></a> FivetoolsDirectory

Root directory of the local 5etools data checkout.
Used to build the enrichment index at ingest time.
Defaults to "5etools" (relative to working dir). Override in container via
<code>EntityIngestion__FivetoolsDirectory</code> env var.
If the directory is absent, enrichment is silently skipped.

```csharp
public string FivetoolsDirectory { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

