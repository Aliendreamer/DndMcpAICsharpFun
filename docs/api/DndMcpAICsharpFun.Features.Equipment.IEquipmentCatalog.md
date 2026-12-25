# <a id="DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog"></a> Interface IEquipmentCatalog

Namespace: [DndMcpAICsharpFun.Features.Equipment](DndMcpAICsharpFun.Features.Equipment.md)  
Assembly: DndMcpAICsharpFun.dll  

Every item of an edition the hero editor can offer, read from the ingested books.

```csharp
public interface IEquipmentCatalog
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_GetAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetAsync\(DndVersion, CancellationToken\)

```csharp
Task<IReadOnlyList<CatalogItem>> GetAsync(DndVersion edition, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>\>

