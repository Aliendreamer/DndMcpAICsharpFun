# <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildEncounterTool"></a> Class BuildEncounterTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BuildEncounterTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildEncounterTool](DndMcpAICsharpFun.Features.Chat.Tools.BuildEncounterTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildEncounterTool__ctor_DndMcpAICsharpFun_Features_Encounters_EncounterDesignService_DndMcpAICsharpFun_Features_Chat_Tools_ToolEditions_"></a> BuildEncounterTool\(EncounterDesignService, ToolEditions\)

```csharp
public BuildEncounterTool(EncounterDesignService encounterService, ToolEditions editions)
```

#### Parameters

`encounterService` [EncounterDesignService](DndMcpAICsharpFun.Features.Encounters.EncounterDesignService.md)

`editions` [ToolEditions](DndMcpAICsharpFun.Features.Chat.Tools.ToolEditions.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildEncounterTool_Description"></a> Description

```csharp
public const string Description = "Build a combat encounter for a target difficulty (Trivial/Easy/Medium/Hard/Deadly) and optional theme, for the signed-in user's party (from campaignId, a campaign the user runs or plays in). Builds swarms — a strong anchor plus multiples of cheaper monsters — returned grouped as {monster, count} (e.g. one hobgoblin leading eight goblins). Rated by the same math as rate_encounter, so a built encounter and a subsequent rate_encounter call agree on its difficulty. Optional maxCr/minCr constrain the candidate monsters' CR range; when omitted, a sensible CR ceiling/floor is derived from the target difficulty band."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildEncounterTool_Name"></a> Name

```csharp
public const string Name = "build_encounter"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildEncounterTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildEncounterTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_String_System_Nullable_System_Int64__System_String_System_Nullable_System_Double__System_Nullable_System_Double__System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, string, long?, string?, double?, double?, CancellationToken\)

```csharp
public Task<BuiltEncounterView> InvokeAsync(CompanionToolContext ctx, string difficulty, long? campaignId, string? theme, double? maxCr, double? minCr, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`difficulty` [string](https://learn.microsoft.com/dotnet/api/system.string)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`maxCr` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`minCr` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuiltEncounterView](DndMcpAICsharpFun.Features.Encounters.BuiltEncounterView.md)\>

