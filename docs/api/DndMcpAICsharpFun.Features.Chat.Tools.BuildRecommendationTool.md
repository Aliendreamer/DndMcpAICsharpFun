# <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildRecommendationTool"></a> Class BuildRecommendationTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BuildRecommendationTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildRecommendationTool](DndMcpAICsharpFun.Features.Chat.Tools.BuildRecommendationTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildRecommendationTool__ctor_DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommenderService_"></a> BuildRecommendationTool\(BuildRecommenderService\)

```csharp
public BuildRecommendationTool(BuildRecommenderService buildRecommender)
```

#### Parameters

`buildRecommender` [BuildRecommenderService](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildRecommendationTool_Description"></a> Description

```csharp
public const string Description = "Recommend a single-class D&D character build for a text concept (e.g. 'a tanky dwarf who controls the battlefield'). YOU pick the class that best fits the concept and pass it as className plus the concept; if the result says the class is not in the corpus (ClassInCorpus false), pick a different class from its availableClasses list and call again. Then recommend a subclass, key feats, and signature spells STRICTLY from the returned cited options, plus ability-score priorities from the returned save proficiencies / spellcasting ability, and explain why it fits the concept. Never invent a subclass, feat, or spell. Single-class only — if the concept implies multiclassing, recommend the primary class and note a dip direction."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildRecommendationTool_Name"></a> Name

```csharp
public const string Name = "recommend_build"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildRecommendationTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildRecommendationTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_String_System_String_System_Nullable_System_Int32__System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, string, string, int?, CancellationToken\)

```csharp
public Task<BuildRecommendation> InvokeAsync(CompanionToolContext ctx, string className, string concept, int? targetLevel, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`concept` [string](https://learn.microsoft.com/dotnet/api/system.string)

`targetLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildRecommendation](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommendation.md)\>

