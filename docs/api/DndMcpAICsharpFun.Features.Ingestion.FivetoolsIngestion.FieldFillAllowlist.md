# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillAllowlist"></a> Class FieldFillAllowlist

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Per-type STRUCTURED-field allowlist for the 5etools field-fill. Structured mechanics only —
never <code>entries</code>/prose (extraction owns content). Covering a type = adding an entry here.

```csharp
public static class FieldFillAllowlist
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FieldFillAllowlist](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FieldFillAllowlist.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillAllowlist_For_DndMcpAICsharpFun_Domain_Entities_EntityType_"></a> For\(EntityType\)

```csharp
public static IReadOnlySet<string>? For(EntityType type)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

#### Returns

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillAllowlist_ForProgrammatic_DndMcpAICsharpFun_Domain_Entities_EntityType_"></a> ForProgrammatic\(EntityType\)

The allowlist for a programmatic entity of <code class="paramref">type</code>: the progression subset for
Class/Subclass, the whole structured allowlist for the origin types (Race, Subrace, Background, Feat: their
extractor never reads these fields) Lore (only <code>featureType</code>) and MagicItem (the bonus fields), otherwise null (skipped).

```csharp
public static IReadOnlySet<string>? ForProgrammatic(EntityType type)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

#### Returns

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

