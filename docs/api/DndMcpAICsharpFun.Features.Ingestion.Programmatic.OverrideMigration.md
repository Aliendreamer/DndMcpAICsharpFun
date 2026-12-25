# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMigration"></a> Class OverrideMigration

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Carries overrides/approvals whose entity vanished after a re-extraction to the entity it was renamed to
(e.g. <code>caasting-time</code> to <code>casting-time</code>). Never guesses: a move needs a clear, unique best match.

```csharp
public static class OverrideMigration
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OverrideMigration](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverrideMigration.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMigration_Migrate_DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__"></a> Migrate\(EntityOverrides, IReadOnlyList<EntityEnvelope\>, IReadOnlyList<EntityEnvelope\>\)

```csharp
public static MigrationResult Migrate(EntityOverrides o, IReadOnlyList<EntityEnvelope> previous, IReadOnlyList<EntityEnvelope> extracted)
```

#### Parameters

`o` [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

`previous` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`extracted` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

#### Returns

 [MigrationResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.MigrationResult.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMigration_NameSimilarity_System_String_System_String_"></a> NameSimilarity\(string, string\)

1 minus the Levenshtein distance over the longer length; 1.0 for two empty names.

```csharp
public static double NameSimilarity(string a, string b)
```

#### Parameters

`a` [string](https://learn.microsoft.com/dotnet/api/system.string)

`b` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

