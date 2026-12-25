# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsFieldMerger"></a> Class FivetoolsFieldMerger

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Fill-missing-only merge of allowlisted 5etools fields onto one entity's Fields. Never
overwrites an extraction/human field; re-derives previously-5etools-filled fields (deterministic);
records provenance in a reserved <code>_fivetoolsFilledFields</code> array. Idempotent.

```csharp
public static class FivetoolsFieldMerger
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsFieldMerger](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsFieldMerger.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsFieldMerger_Merge_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlySet_System_String__System_Text_Json_JsonElement_"></a> Merge\(JsonElement, IReadOnlySet<string\>, JsonElement\)

```csharp
public static (JsonElement Fields, bool Changed) Merge(JsonElement entityFields, IReadOnlySet<string> allowlist, JsonElement fivetoolsFields)
```

#### Parameters

`entityFields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`allowlist` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`fivetoolsFields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 \([JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) [Fields](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.text.json.jsonelement,system.boolean\-.fields), [bool](https://learn.microsoft.com/dotnet/api/system.boolean) [Changed](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.text.json.jsonelement,system.boolean\-.changed)\)

