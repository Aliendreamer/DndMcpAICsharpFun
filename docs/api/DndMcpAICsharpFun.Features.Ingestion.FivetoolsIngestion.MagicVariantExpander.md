# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_MagicVariantExpander"></a> Class MagicVariantExpander

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Expands 5etools <code>magicvariant</code> templates (<code>magicvariants.json</code>) — e.g. "+1 Weapon" — into
concrete synthetic magic-item `JsonElement`s, one per matching base item from
<code>items-base.json</code>'s <code>baseitem</code> pool. 5etools stores templated <code>+N</code> items this way
rather than as concrete <code>items.json</code> records, so without this expansion recall would never
match extracted names like "+1 Longsword" and backfill would never fill the gap.

```csharp
public static class MagicVariantExpander
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicVariantExpander](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.MagicVariantExpander.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Remarks

Pure function of the two source files; no state. Synthetic items are produced across ALL sources —
each tagged with its own <code>inherits.source</code> (which can differ variant to variant) — so callers
apply their own source/rarity filtering (mirroring how <code>items.json</code> records are consumed).

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_MagicVariantExpander_Expand_System_String_"></a> Expand\(string\)

```csharp
public static IEnumerable<JsonElement> Expand(string fivetoolsDir)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

