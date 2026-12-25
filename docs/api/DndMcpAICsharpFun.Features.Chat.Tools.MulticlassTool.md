# <a id="DndMcpAICsharpFun_Features_Chat_Tools_MulticlassTool"></a> Class MulticlassTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class MulticlassTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassTool](DndMcpAICsharpFun.Features.Chat.Tools.MulticlassTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_MulticlassTool__ctor_DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_"></a> MulticlassTool\(CharacterResolutionService, IClassDataSource\)

```csharp
public MulticlassTool(CharacterResolutionService resolutionService, IClassDataSource classData)
```

#### Parameters

`resolutionService` [CharacterResolutionService](DndMcpAICsharpFun.Features.Resolution.CharacterResolutionService.md)

`classData` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_MulticlassTool_Description"></a> Description

```csharp
public const string Description = "Check whether the signed-in user's hero snapshot may multiclass into a given class (targetClass, e.g. \"Rogue\"). Returns allowed/not-allowed with the failed ability-score prerequisite and the reduced proficiency subset the class grants. Works for any combination, caster or not. With heroSnapshotId 0 (no saved hero) it gives the class's general ability-score prerequisite."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_MulticlassTool_Name"></a> Name

```csharp
public const string Name = "multiclass_prerequisites"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_MulticlassTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_MulticlassTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_Int64_System_String_System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, long, string, CancellationToken\)

```csharp
public Task<ResolvedFact> InvokeAsync(CompanionToolContext ctx, long heroSnapshotId, string targetClass, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)\>

