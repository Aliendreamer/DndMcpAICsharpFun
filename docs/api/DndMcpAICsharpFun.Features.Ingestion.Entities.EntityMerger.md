# <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityMerger"></a> Class EntityMerger

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Entities](DndMcpAICsharpFun.Features.Ingestion.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class EntityMerger
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityMerger](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityMerger.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityMerger_Merge_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> Merge\(EntityEnvelope, EntityEnvelope\)

Merges <code class="paramref">canonical</code> (LLM-extracted) with <code class="paramref">existing</code>
(typically a 5etools file record or a prior Qdrant point).

Merge rules (per spec):

<ul><li><code>fields</code> — recursive deep merge: narrative keys (prose) from canonical;
    all other keys from existing when present and non-empty; missing keys kept from
    canonical.</li><li><code>canonicalText</code> — canonical always wins.</li><li><code>name</code> — existing clean name unless canonical.DataSource == "manual".</li><li><code>type</code> — existing when canonical type is Class.</li><li><code>srd/srd52/basicRules2024</code> — existing when existing.DataSource == "5etools".</li><li><code>keywords</code> — union of both.</li><li><code>page</code> — existing when set.</li><li><code>DataSource</code> — "llm" unless canonical was "manual".</li></ul>

This method is pure — neither input is mutated.

```csharp
public static EntityEnvelope Merge(EntityEnvelope canonical, EntityEnvelope existing)
```

#### Parameters

`canonical` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`existing` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

