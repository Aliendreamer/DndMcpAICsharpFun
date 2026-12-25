# <a id="DndMcpAICsharpFun_Features_Chat_Tools_DowntimeTool"></a> Class DowntimeTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class DowntimeTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DowntimeTool](DndMcpAICsharpFun.Features.Chat.Tools.DowntimeTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_DowntimeTool__ctor_DndMcpAICsharpFun_Features_Downtime_DowntimeService_"></a> DowntimeTool\(DowntimeService\)

```csharp
public DowntimeTool(DowntimeService downtimeService)
```

#### Parameters

`downtimeService` [DowntimeService](DndMcpAICsharpFun.Features.Downtime.DowntimeService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_DowntimeTool_Description"></a> Description

```csharp
public const string Description = "Plan a D&D DOWNTIME activity (crafting an item, training, carousing, running a business, scribing a spell scroll, research, etc.). Pass the activity as free text (e.g. 'craft plate armor', 'run a tavern for a month'). Returns cited rule passages retrieved ONLY from the downtime rulebooks (Xanathar's + DMG). Compose a downtime plan STRICTLY from the returned passages — the activity's TIME cost, GOLD cost, and outcome — and CITE each (source book + section); if no passages are returned, say the rules don't detail this activity — never invent times or costs. Not tied to any campaign or character."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_DowntimeTool_Name"></a> Name

```csharp
public const string Name = "plan_downtime"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_DowntimeTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_DowntimeTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_String_System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, string, CancellationToken\)

```csharp
public Task<DowntimePlanResult> InvokeAsync(CompanionToolContext ctx, string activity, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`activity` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DowntimePlanResult](DndMcpAICsharpFun.Features.Downtime.DowntimePlanResult.md)\>

