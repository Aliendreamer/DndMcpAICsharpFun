# <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules"></a> Class McpEditionRules

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

Which tools need an explicit edition over MCP, how the value is read, and where a missing one may come
from (a campaign the caller has a role in). Chat tool schemas are untouched; this is the MCP-only layer.

```csharp
public sealed class McpEditionRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[McpEditionRules](DndMcpAICsharpFun.Features.Mcp.McpEditionRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules__ctor_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_"></a> McpEditionRules\(CampaignRepository, HeroRepository\)

Which tools need an explicit edition over MCP, how the value is read, and where a missing one may come
from (a campaign the caller has a role in). Chat tool schemas are untouched; this is the MCP-only layer.

```csharp
public McpEditionRules(CampaignRepository campaigns, HeroRepository heroes)
```

#### Parameters

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_BadValueError"></a> BadValueError

```csharp
public const string BadValueError = "edition must be the string \"2014\" or \"2024\""
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_Edition2014Text"></a> Edition2014Text

```csharp
public const string Edition2014Text = "2014"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_Edition2024Text"></a> Edition2024Text

```csharp
public const string Edition2024Text = "2024"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_RequiredError"></a> RequiredError

```csharp
public const string RequiredError = "edition is required: \"2014\" or \"2024\""
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_Optional"></a> Optional

Edition-neutral tools: the edition may be omitted.

```csharp
public static IReadOnlySet<string> Optional { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_Required"></a> Required

Core-book tools: a missing edition is an error (unless an owned campaign supplies it).

```csharp
public static IReadOnlySet<string> Required { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_ResolveAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Int64_System_Threading_CancellationToken_"></a> ResolveAsync\(string, IReadOnlyDictionary<string, JsonElement\>, long, CancellationToken\)

The edition a call runs in: the explicit argument, else the edition of a campaign the caller has a role in (from
<code>campaignId</code> or the campaign of <code>heroSnapshotId</code>), else an error for a required tool, else null.

```csharp
public Task<EditionResolution> ResolveAsync(string toolName, IReadOnlyDictionary<string, JsonElement> args, long userId, CancellationToken ct)
```

#### Parameters

`toolName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`args` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EditionResolution](DndMcpAICsharpFun.Features.Mcp.EditionResolution.md)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_McpEditionRules_TryParse_System_Nullable_System_Text_Json_JsonElement__DndMcpAICsharpFun_Domain_DndVersion__System_String__"></a> TryParse\(JsonElement?, out DndVersion, out string?\)

Only JSON strings "2014" / "2024"; never numbers and never enum names.

```csharp
public static bool TryParse(JsonElement? value, out DndVersion edition, out string? error)
```

#### Parameters

`value` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

