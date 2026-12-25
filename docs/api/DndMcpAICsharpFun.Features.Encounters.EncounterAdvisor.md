# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor"></a> Class EncounterAdvisor

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The model as advisor of the encounter builder. It comments on the encounter and suggests two or three changes;
it never does the math: every rating comes from `LiveRating`, and a suggested monster must exist in the
filtered list (`ProposalResolver`). One small dedicated prompt on the app's chat client, no tools, no persona.
The prompt and the answer are never logged.

```csharp
public sealed class EncounterAdvisor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterAdvisor](DndMcpAICsharpFun.Features.Encounters.EncounterAdvisor.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor__ctor_Microsoft_Extensions_AI_IChatClient_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor__System_Nullable_System_TimeSpan__"></a> EncounterAdvisor\(IChatClient, ILogger<EncounterAdvisor\>?, TimeSpan?\)

The model as advisor of the encounter builder. It comments on the encounter and suggests two or three changes;
it never does the math: every rating comes from `LiveRating`, and a suggested monster must exist in the
filtered list (`ProposalResolver`). One small dedicated prompt on the app's chat client, no tools, no persona.
The prompt and the answer are never logged.

```csharp
public EncounterAdvisor(IChatClient chat, ILogger<EncounterAdvisor>? log = null, TimeSpan? timeout = null)
```

#### Parameters

`chat` IChatClient

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[EncounterAdvisor](DndMcpAICsharpFun.Features.Encounters.EncounterAdvisor.md)\>?

`timeout` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_DefaultTimeout"></a> DefaultTimeout

```csharp
public static readonly TimeSpan DefaultTimeout
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_NeedMonsters"></a> NeedMonsters

```csharp
public const string NeedMonsters = "Add a monster first."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_NothingUsable"></a> NothingUsable

```csharp
public const string NothingUsable = "The advisor had no usable suggestion for that. Try wording the request differently."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_TooSlow"></a> TooSlow

```csharp
public const string TooSlow = "The advisor took too long. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_Unavailable"></a> Unavailable

```csharp
public const string Unavailable = "The advisor is not available right now. Try again in a moment."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_Unreadable"></a> Unreadable

```csharp
public const string Unreadable = "The advisor's answer could not be used. Try again, or word the request differently."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_CommentAsync_DndMcpAICsharpFun_Features_Encounters_AdvisorContext_System_Threading_CancellationToken_"></a> CommentAsync\(AdvisorContext, CancellationToken\)

```csharp
public Task<AdvisorComment> CommentAsync(AdvisorContext ctx, CancellationToken ct)
```

#### Parameters

`ctx` [AdvisorContext](DndMcpAICsharpFun.Features.Encounters.AdvisorContext.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[AdvisorComment](DndMcpAICsharpFun.Features.Encounters.AdvisorComment.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAdvisor_SuggestAsync_DndMcpAICsharpFun_Features_Encounters_AdvisorContext_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__System_Threading_CancellationToken_"></a> SuggestAsync\(AdvisorContext, string, IReadOnlyList<MonsterRef\>, CancellationToken\)

```csharp
public Task<AdvisorSuggestions> SuggestAsync(AdvisorContext ctx, string request, IReadOnlyList<MonsterRef> pool, CancellationToken ct)
```

#### Parameters

`ctx` [AdvisorContext](DndMcpAICsharpFun.Features.Encounters.AdvisorContext.md)

`request` [string](https://learn.microsoft.com/dotnet/api/system.string)

`pool` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[AdvisorSuggestions](DndMcpAICsharpFun.Features.Encounters.AdvisorSuggestions.md)\>

