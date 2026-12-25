# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TrimRescue"></a> Class TrimRescue

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Keeps printed text that a <code>canonicalText</code> override removed from an entity and that no other entity holds,
as a flagged Lore "rescue" entity so the review can keep or decline it.

```csharp
public static class TrimRescue
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TrimRescue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.TrimRescue.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TrimRescue_Suffix"></a> Suffix

```csharp
public const string Suffix = "-trimmed"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TrimRescue_TextCompleteCheck"></a> TextCompleteCheck

```csharp
public const string TextCompleteCheck = "text-complete"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TrimRescue_Compute_System_Collections_Generic_IReadOnlyList_System_ValueTuple_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_String___System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__"></a> Compute\(IReadOnlyList<\(EntityEnvelope Host, string BaseText\)\>, IReadOnlyList<EntityEnvelope\>\)

```csharp
public static IReadOnlyList<EntityEnvelope> Compute(IReadOnlyList<(EntityEnvelope Host, string BaseText)> trimmedHosts, IReadOnlyList<EntityEnvelope> finalEntities)
```

#### Parameters

`trimmedHosts` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md) [Host](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.entities.entityenvelope,system.string\-.host), [string](https://learn.microsoft.com/dotnet/api/system.string) [BaseText](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.entities.entityenvelope,system.string\-.basetext)\)\>

`finalEntities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TrimRescue_IsRescueId_System_String_"></a> IsRescueId\(string\)

```csharp
public static bool IsRescueId(string id)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TrimRescue_RescueId_System_String_System_Collections_Generic_IReadOnlySet_System_String__"></a> RescueId\(string, IReadOnlySet<string\>\)

```csharp
public static string RescueId(string hostId, IReadOnlySet<string> existingIds)
```

#### Parameters

`hostId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`existingIds` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

