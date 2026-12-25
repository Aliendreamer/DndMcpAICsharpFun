# <a id="DndMcpAICsharpFun_Features_Chat_Tools_CharacterFeatureTool"></a> Class CharacterFeatureTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CharacterFeatureTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CharacterFeatureTool](DndMcpAICsharpFun.Features.Chat.Tools.CharacterFeatureTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CharacterFeatureTool__ctor_DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_"></a> CharacterFeatureTool\(CharacterResolutionService\)

```csharp
public CharacterFeatureTool(CharacterResolutionService resolutionService)
```

#### Parameters

`resolutionService` [CharacterResolutionService](DndMcpAICsharpFun.Features.Resolution.CharacterResolutionService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CharacterFeatureTool_Description"></a> Description

```csharp
public const string Description = "Compute a character-specific, cited rule fact for a hero snapshot the signed-in user owns. Supported features: \"breath weapon\", \"spell slots\" (multiclass-aware combined caster level; Warlock pact reported separately), \"spell save dc\" (one value per caster class), \"spell attack\" (spell attack bonus per caster class), \"class features\" (base-class features by level + proficiency bonus, per class), \"subclass spells\" (spells a spellcasting subclass grants, up to the character's level). Returns the value plus the rule components and their source provenance."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CharacterFeatureTool_Name"></a> Name

```csharp
public const string Name = "resolve_character_feature"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CharacterFeatureTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CharacterFeatureTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_Int64_System_String_System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, long, string, CancellationToken\)

```csharp
public Task<ResolvedFact> InvokeAsync(CompanionToolContext ctx, long heroSnapshotId, string feature, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`feature` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)\>

