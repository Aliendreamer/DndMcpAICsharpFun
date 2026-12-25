# <a id="DndMcpAICsharpFun_Features_Chat_Tools_RulesTool"></a> Class RulesTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class RulesTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RulesTool](DndMcpAICsharpFun.Features.Chat.Tools.RulesTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RulesTool__ctor_DndMcpAICsharpFun_Features_Rules_RulesAdjudicationService_"></a> RulesTool\(RulesAdjudicationService\)

```csharp
public RulesTool(RulesAdjudicationService rulesAdjudicationService)
```

#### Parameters

`rulesAdjudicationService` [RulesAdjudicationService](DndMcpAICsharpFun.Features.Rules.RulesAdjudicationService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RulesTool_Description"></a> Description

```csharp
public const string Description = "Answer a D&D RULES question (including multi-rule interactions like 'can I grapple a creature that's already prone?'). Identify the DISTINCT rules the question involves and pass them as ruleTopics (e.g. [\"grappling\", \"prone condition\"]) so each rule is grounded on its own retrieval; omit ruleTopics for a simple single-rule question. Returns cited rule passages retrieved ONLY from the core rulebooks, the best-matching rule or class text first. Compose your ruling STRICTLY from the returned passages: NAME each rule you combine and CITE it (source book + section); where the rules don't explicitly resolve an interaction, say so and distinguish rules-as-written from a DM ruling; if no passages are returned, say the rules don't directly cover it — never invent a rule. Not tied to any campaign or character."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RulesTool_Name"></a> Name

```csharp
public const string Name = "ask_rules"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RulesTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_RulesTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_String_System_String___System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, string, string\[\]?, CancellationToken\)

```csharp
public Task<RulesRulingResult> InvokeAsync(CompanionToolContext ctx, string question, string[]? ruleTopics, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ruleTopics` [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RulesRulingResult](DndMcpAICsharpFun.Features.Rules.RulesRulingResult.md)\>

