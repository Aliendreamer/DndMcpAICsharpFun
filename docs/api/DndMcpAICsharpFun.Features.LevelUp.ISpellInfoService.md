# <a id="DndMcpAICsharpFun_Features_LevelUp_ISpellInfoService"></a> Interface ISpellInfoService

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface ISpellInfoService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_ISpellInfoService_GetAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetAsync\(string, DndVersion, CancellationToken\)

The spell of that exact name in the edition, or null when the books on file do not have it.

```csharp
Task<SpellInfo?> GetAsync(string name, DndVersion edition, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)?\>

