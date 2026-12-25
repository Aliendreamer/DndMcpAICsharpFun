# <a id="DndMcpAICsharpFun_Features_Resolution_IFeatureUseSource"></a> Interface IFeatureUseSource

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IFeatureUseSource
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_IFeatureUseSource_ListAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ListAsync\(DndVersion, CancellationToken\)

```csharp
Task<IReadOnlyList<FeatureUse>> ListAsync(DndVersion edition, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)\>\>

