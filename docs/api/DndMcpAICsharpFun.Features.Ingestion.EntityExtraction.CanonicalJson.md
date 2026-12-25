# <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJson"></a> Class CanonicalJson

Namespace: [DndMcpAICsharpFun.Features.Ingestion.EntityExtraction](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.md)  
Assembly: DndMcpAICsharpFun.dll  

Single source-of-truth for canonical JSON (de)serialization settings.
All writers of canonical *.json files share these options so that
enum values are consistently written as strings and formatting is uniform.

```csharp
public static class CanonicalJson
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalJson](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJson.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJson_WriteOptions"></a> WriteOptions

```csharp
public static readonly JsonSerializerOptions WriteOptions
```

#### Field Value

 [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)

