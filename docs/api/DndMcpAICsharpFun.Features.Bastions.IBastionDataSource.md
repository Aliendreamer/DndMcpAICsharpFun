# <a id="DndMcpAICsharpFun_Features_Bastions_IBastionDataSource"></a> Interface IBastionDataSource

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Cached Bastion facility and rules data for the engine.

```csharp
public interface IBastionDataSource
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_IBastionDataSource_GetFacilitiesAsync_System_Threading_CancellationToken_"></a> GetFacilitiesAsync\(CancellationToken\)

Every 2024 Bastion facility, basic first then by level and name.

```csharp
Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_IBastionDataSource_GetRulesAsync_System_Threading_CancellationToken_"></a> GetRulesAsync\(CancellationToken\)

The slot, price, crafting and event tables.

```csharp
Task<BastionRules> GetRulesAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)\>

