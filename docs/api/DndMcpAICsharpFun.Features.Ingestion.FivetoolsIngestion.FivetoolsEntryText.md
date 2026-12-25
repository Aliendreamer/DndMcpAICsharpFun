# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsEntryText"></a> Class FivetoolsEntryText

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Recursively flattens a 5etools <code>entries</code> JSON array — plain strings, nested
<code>entries</code>/<code>section</code> blocks, <code>list</code>, <code>table</code>, and <code>item</code>/<code>itemSpell</code>
shapes — into a single description string, stripping 5etools inline tags (e.g. <code>{@dice 1d4}</code>,
<code>{@item Rope|PHB}</code>) down to their display text. Unrecognised shapes are skipped rather than
throwing, so malformed or future 5etools entry types degrade gracefully.

```csharp
public static class FivetoolsEntryText
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsEntryText](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsEntryText.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsEntryText_Flatten_System_Text_Json_JsonElement_"></a> Flatten\(JsonElement\)

Flattens a 5etools <code>entries</code> array into a single string. Returns <code>""</code> when
<code class="paramref">entriesArray</code> is not a JSON array (including an absent/default element).

```csharp
public static string Flatten(JsonElement entriesArray)
```

#### Parameters

`entriesArray` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsEntryText_ToRendererEntries_System_Text_Json_JsonElement_System_String_"></a> ToRendererEntries\(JsonElement, string\)

Builds the canonical <code>entries</code> field-array shape the <code>ISimpleEntityRenderer</code>s
(and the hand-authored <code>Schemas/canonical/*Fields.schema.json</code> overrides) expect: a
single flattened prose string wrapping the source's raw <code>entries</code> array (or an empty
array when absent/blank) — a plain string as the FIRST element, which is what
<code>RendererHelpers.FirstEntryText</code> requires, unlike the raw 5etools shape where
<code>entries[0]</code> is frequently a nested <code>list</code>/<code>entries</code> object.

```csharp
public static JsonArray ToRendererEntries(JsonElement source, string prop = "entries")
```

#### Parameters

`source` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`prop` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [JsonArray](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonarray)

