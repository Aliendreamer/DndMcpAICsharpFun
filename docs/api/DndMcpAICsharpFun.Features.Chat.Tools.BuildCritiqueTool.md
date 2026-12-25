# <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildCritiqueTool"></a> Class BuildCritiqueTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BuildCritiqueTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildCritiqueTool](DndMcpAICsharpFun.Features.Chat.Tools.BuildCritiqueTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildCritiqueTool__ctor_DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritiqueService_"></a> BuildCritiqueTool\(BuildCritiqueService\)

```csharp
public BuildCritiqueTool(BuildCritiqueService critiqueService)
```

#### Parameters

`critiqueService` [BuildCritiqueService](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritiqueService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildCritiqueTool_Description"></a> Description

```csharp
public const string Description = "Review a hero snapshot the signed-in user owns and critique the build. Returns grounded findings — untaken choices (a subclass not chosen, class features not recorded), stat inconsistencies (recorded save DC/attack/slots vs computed), and ability misalignment. Frame these into a critique anchored to the findings; do NOT invent problems or free-judge. Where a finding suggests it, hand off: an untaken subclass/feature → suggest plan_level_up; an ability misalignment → suggest recommend_build."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildCritiqueTool_Name"></a> Name

```csharp
public const string Name = "critique_build"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildCritiqueTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_BuildCritiqueTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_Int64_System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, long, CancellationToken\)

```csharp
public Task<BuildCritique> InvokeAsync(CompanionToolContext ctx, long heroSnapshotId, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildCritique](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritique.md)\>

