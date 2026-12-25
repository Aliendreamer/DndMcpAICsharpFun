# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger"></a> Class OverrideMerger

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Re-applies admin overrides over freshly extracted entities and derives each entity's disposition.

```csharp
public static class OverrideMerger
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OverrideMerger](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverrideMerger.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_DriftCheck"></a> DriftCheck

```csharp
public const string DriftCheck = "override-drift"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_EntryLevelCheck"></a> EntryLevelCheck

```csharp
public const string EntryLevelCheck = "entry-level"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_NameWordsKnownCheck"></a> NameWordsKnownCheck

```csharp
public const string NameWordsKnownCheck = "name-words-known"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_RelatedLoreField"></a> RelatedLoreField

```csharp
public const string RelatedLoreField = "relatedLore"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_TypeField"></a> TypeField

```csharp
public const string TypeField = "type"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_UnappliedCheck"></a> UnappliedCheck

```csharp
public const string UnappliedCheck = "override-unapplied"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_Apply_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_"></a> Apply\(IReadOnlyList<EntityEnvelope\>, EntityOverrides\)

```csharp
public static MergeResult Apply(IReadOnlyList<EntityEnvelope> extracted, EntityOverrides o)
```

#### Parameters

`extracted` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`o` [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

#### Returns

 [MergeResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.MergeResult.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_ApprovalFor_DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_System_String_"></a> ApprovalFor\(EntityOverrides, string\)

```csharp
public static Approval? ApprovalFor(EntityOverrides o, string entityId)
```

#### Parameters

`o` [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Approval](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Approval.md)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_DriftNow_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride_"></a> DriftNow\(EntityEnvelope, FieldOverride\)

The re-extracted value recorded in an unresolved drift check for <code class="paramref">ov</code>, or null when the entity
has no such check. A JSON null current value comes back as a JsonElement of kind Null.

```csharp
public static JsonElement? DriftNow(EntityEnvelope e, FieldOverride ov)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`ov` [FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)

#### Returns

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_GetValue_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_String_"></a> GetValue\(EntityEnvelope, string\)

The entity's current value at <code class="paramref">field</code>, or null when the path does not resolve.

```csharp
public static JsonElement? GetValue(EntityEnvelope e, string field)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`field` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_IsDeclined_DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_System_String_"></a> IsDeclined\(EntityOverrides, string\)

True when the overrides file records a decline for the entity.

```csharp
public static bool IsDeclined(EntityOverrides o, string entityId)
```

#### Parameters

`o` [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_IsWaivable_System_String_"></a> IsWaivable\(string\)

Override drift and unapplied overrides can never be waived by an approval.

```csharp
public static bool IsWaivable(string checkName)
```

#### Parameters

`checkName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_Reapply_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_"></a> Reapply\(IReadOnlyList<EntityEnvelope\>, EntityOverrides\)

Re-applies the overrides and approvals to entities that already hold an earlier application (the current canonical
file, no re-extraction): an override whose value is already in place is left alone, and stale
drift / unapplied checks are dropped and re-derived.

```csharp
public static MergeResult Reapply(IReadOnlyList<EntityEnvelope> current, EntityOverrides o)
```

#### Parameters

`current` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`o` [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

#### Returns

 [MergeResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.MergeResult.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_SetDisposition_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval_System_Boolean_"></a> SetDisposition\(EntityEnvelope, Approval?, bool\)

```csharp
public static EntityEnvelope SetDisposition(EntityEnvelope e, Approval? approval, bool declined = false)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`approval` [Approval](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Approval.md)?

`declined` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_TryGetValue_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_String_System_Text_Json_JsonElement__"></a> TryGetValue\(EntityEnvelope, string, out JsonElement\)

Like `GetValue` but distinguishes an absent path (returns false) from a JSON null
(returns true with a Null-kind element).

```csharp
public static bool TryGetValue(EntityEnvelope e, string field, out JsonElement value)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`field` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_TryRemoveKey_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_String_"></a> TryRemoveKey\(EntityEnvelope, string\)

Deletes the object key at <code class="paramref">field</code>; false when the path is not an object key under fields.

```csharp
public static EntityEnvelope? TryRemoveKey(EntityEnvelope e, string field)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`field` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_TrySet_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_String_System_Text_Json_JsonElement_System_String__"></a> TrySet\(EntityEnvelope, string, JsonElement, out string\)

Sets one field on a copy of <code class="paramref">e</code>; null (with <code class="paramref">why</code>) if it cannot be applied.

```csharp
public static EntityEnvelope? TrySet(EntityEnvelope e, string field, JsonElement value, out string why)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`field` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`why` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_ValidatePath_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_String_"></a> ValidatePath\(EntityEnvelope, string\)

True for <code>name</code>, <code>canonicalText</code>, and <code>fields.…</code> paths that resolve to an existing value
(including JSON null), or to a new leaf key directly under an existing object. A missing parent is invalid.

```csharp
public static bool ValidatePath(EntityEnvelope e, string field)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`field` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverrideMerger_WaivableFailedChecks_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> WaivableFailedChecks\(EntityEnvelope\)

The names of the entity's currently failing checks that an approval may waive.

```csharp
public static IReadOnlyList<string> WaivableFailedChecks(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

