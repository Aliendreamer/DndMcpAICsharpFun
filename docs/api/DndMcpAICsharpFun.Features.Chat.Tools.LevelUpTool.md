# <a id="DndMcpAICsharpFun_Features_Chat_Tools_LevelUpTool"></a> Class LevelUpTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class LevelUpTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpTool](DndMcpAICsharpFun.Features.Chat.Tools.LevelUpTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_LevelUpTool__ctor_DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdviceService_"></a> LevelUpTool\(LevelUpAdviceService\)

```csharp
public LevelUpTool(LevelUpAdviceService levelUpService)
```

#### Parameters

`levelUpService` [LevelUpAdviceService](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdviceService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_LevelUpTool_Description"></a> Description

```csharp
public const string Description = "Plan the next level-up for a hero snapshot the signed-in user owns. Omit heroSnapshotId unless the user's own saved hero id is known; for a level/class the user just told you, pass className and currentLevel (1-19). Returns, for each way to advance (each existing class, plus legal new-class dips when considerDip is true), the rule-grounded delta (HP, proficiency bonus, spell-slot change, features gained) and the real cited options for each open choice (ability-score-or-feat, subclass, new spells). RECOMMEND a specific pick with reasons that reference the character's own sheet, but ONLY from the options returned here — never invent a feat, subclass, or spell. targetClass (optional) limits advice to one class."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_LevelUpTool_Name"></a> Name

```csharp
public const string Name = "plan_level_up"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_LevelUpTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_LevelUpTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_Nullable_System_Int64__System_String_System_Nullable_System_Int32__System_String_System_String_System_Nullable_System_Boolean__System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, long?, string?, int?, string?, string?, bool?, CancellationToken\)

The plan, or a sentence that tells the model what is missing.

```csharp
public Task<object> InvokeAsync(CompanionToolContext ctx, long? heroSnapshotId, string? className, int? currentLevel, string? subclass, string? targetClass, bool? considerDip, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`currentLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`considerDip` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[object](https://learn.microsoft.com/dotnet/api/system.object)\>

