# <a id="DndMcpAICsharpFun_Features_Chat_Tools_RateEncounterTool"></a> Class RateEncounterTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class RateEncounterTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RateEncounterTool](DndMcpAICsharpFun.Features.Chat.Tools.RateEncounterTool.md)

#### Implements

[ICompanionTool](DndMcpAICsharpFun.Features.Chat.Tools.ICompanionTool.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RateEncounterTool__ctor_DndMcpAICsharpFun_Features_Encounters_EncounterDesignService_DndMcpAICsharpFun_Features_Chat_Tools_ToolEditions_"></a> RateEncounterTool\(EncounterDesignService, ToolEditions\)

```csharp
public RateEncounterTool(EncounterDesignService encounterService, ToolEditions editions)
```

#### Parameters

`encounterService` [EncounterDesignService](DndMcpAICsharpFun.Features.Encounters.EncounterDesignService.md)

`editions` [ToolEditions](DndMcpAICsharpFun.Features.Chat.Tools.ToolEditions.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RateEncounterTool_Description"></a> Description

```csharp
public const string Description = "Rate a combat encounter's difficulty (Trivial/Easy/Medium/Hard/Deadly) for the signed-in user's party. The party comes from a campaign the user runs or plays in (campaignId) or an explicit partyLevels list (one level per party member); partyLevels overrides campaignId when supplied. monsters is a list of {name, quantity} pairs — name is an entity id or free-text name to look up, quantity is how many of it (e.g. eight goblins is one pair {name:\"goblin\", quantity:8})."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RateEncounterTool_Name"></a> Name

```csharp
public const string Name = "rate_encounter"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RateEncounterTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RateEncounterTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_DndMcpAICsharpFun_Features_Encounters_MonsterQuantity___System_Nullable_System_Int64__System_Int32___System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, MonsterQuantity\[\], long?, int\[\]?, CancellationToken\)

```csharp
public Task<EncounterAssessment> InvokeAsync(CompanionToolContext ctx, MonsterQuantity[] monsters, long? campaignId, int[]? partyLevels, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`monsters` [MonsterQuantity](DndMcpAICsharpFun.Features.Encounters.MonsterQuantity.md)\[\]

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`partyLevels` [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)\>

