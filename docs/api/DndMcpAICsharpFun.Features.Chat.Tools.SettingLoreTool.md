# <a id="DndMcpAICsharpFun_Features_Chat_Tools_SettingLoreTool"></a> Class SettingLoreTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class SettingLoreTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SettingLoreTool](DndMcpAICsharpFun.Features.Chat.Tools.SettingLoreTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SettingLoreTool__ctor_DndMcpAICsharpFun_Features_Lore_SettingLoreService_"></a> SettingLoreTool\(SettingLoreService\)

```csharp
public SettingLoreTool(SettingLoreService settingLoreService)
```

#### Parameters

`settingLoreService` [SettingLoreService](DndMcpAICsharpFun.Features.Lore.SettingLoreService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SettingLoreTool_Description"></a> Description

```csharp
public const string Description = "Answer a lore/worldbuilding question about a SETTING (e.g. Eberron, Ravenloft) from its source books. Pass the question, and the setting name if the question names one. Pass campaignId ONLY when the user gave you the id of a campaign they run or play in — never make one up. Returns cited passages. Compose your answer STRICTLY from the returned passages and CITE each (source book + section); if no passages are returned, say the sources don't cover it — never invent world lore."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SettingLoreTool_Name"></a> Name

```csharp
public const string Name = "ask_setting_lore"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SettingLoreTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SettingLoreTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_String_System_String_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, string, string?, long?, CancellationToken\)

```csharp
public Task<SettingLoreResult> InvokeAsync(CompanionToolContext ctx, string question, string? setting, long? campaignId, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)\>

