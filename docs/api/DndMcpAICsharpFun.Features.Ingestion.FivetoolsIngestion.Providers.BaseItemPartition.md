# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_BaseItemPartition"></a> Class BaseItemPartition

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.md)  
Assembly: DndMcpAICsharpFun.dll  

The ONE partition definition shared by `ItemBackfillProvider`,
`WeaponBackfillProvider`, and `ArmorBackfillProvider` so a mundane
base item is claimed by exactly one of the three. Classification mirrors the existing
field-fill mappers (`FivetoolsWeaponMapper`,
`FivetoolsArmorMapper`): a <code>"weaponCategory"</code> property means Weapon;
a <code>"type"</code> code of LA/MA/HA/S (armor — any <code>"|SOURCE"</code> suffix stripped, e.g.
<code>"LA|XPHB"</code> -&gt; <code>"LA"</code>) means Armor; everything else mundane is Item. Rarity-present
items (magic items, handled entirely separately by `MagicItemBackfillProvider`)
are excluded via `IsMundane` — the exact complement of that provider's
rarity-present filter — so none of the three ever double-counts a magic item.

```csharp
public static class BaseItemPartition
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BaseItemPartition](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BaseItemPartition.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_BaseItemPartition_Classify_System_Text_Json_JsonElement_"></a> Classify\(JsonElement\)

```csharp
public static BaseItemPartition.Kind Classify(JsonElement item)
```

#### Parameters

`item` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [BaseItemPartition](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BaseItemPartition.md).[Kind](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BaseItemPartition.Kind.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_BaseItemPartition_EnumerateRoster_System_String_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_BaseItemPartition_Kind_"></a> EnumerateRoster\(string, Kind\)

Enumerates every mundane (non-magic) element of the given <code class="paramref">kind</code>
across items-base.json's "baseitem" array and items.json's mundane "item" entries.

```csharp
public static IEnumerable<JsonElement> EnumerateRoster(string fivetoolsDir, BaseItemPartition.Kind kind)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

`kind` [BaseItemPartition](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BaseItemPartition.md).[Kind](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BaseItemPartition.Kind.md)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_BaseItemPartition_IsMundane_System_Text_Json_JsonElement_"></a> IsMundane\(JsonElement\)

True when the item is NOT a magic item: rarity absent, or rarity == "none".

```csharp
public static bool IsMundane(JsonElement item)
```

#### Parameters

`item` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_BaseItemPartition_StripSource_System_String_"></a> StripSource\(string\)

Strips a trailing <code>"|SOURCE"</code> suffix from a 5etools type code, e.g.
<code>"LA|XPHB"</code> -&gt; <code>"LA"</code>.

```csharp
public static string StripSource(string code)
```

#### Parameters

`code` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

