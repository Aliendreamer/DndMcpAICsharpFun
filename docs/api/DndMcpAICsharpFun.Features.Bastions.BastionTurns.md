# <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurns"></a> Class BastionTurns

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure turn resolution: validates the orders, prices them from the book data, releases finished work and
advances the day. No database, no clock; the roll is injected.

```csharp
public static class BastionTurns
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionTurns](DndMcpAICsharpFun.Features.Bastions.BastionTurns.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurns_CraftingTable"></a> CraftingTable

```csharp
public const string CraftingTable = "Magic Item Crafting"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurns_JoinOr_System_Collections_Generic_IReadOnlyList_System_String__"></a> JoinOr\(IReadOnlyList<string\>\)

"Common", "Common or Uncommon", "A, B or C".

```csharp
public static string JoinOr(IReadOnlyList<string> items)
```

#### Parameters

`items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurns_Resolve_DndMcpAICsharpFun_Domain_Bastion_DndMcpAICsharpFun_Features_Bastions_BastionPlan_DndMcpAICsharpFun_Features_Bastions_BastionTurnRequest_DndMcpAICsharpFun_Features_Bastions_BastionRules_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FacilityData__System_Func_System_Int32_System_Int32__System_Int32_"></a> Resolve\(Bastion, BastionPlan, BastionTurnRequest, BastionRules, IReadOnlyList<FacilityData\>, Func<int, int\>, int\)

```csharp
public static TurnResult Resolve(Bastion bastion, BastionPlan plan, BastionTurnRequest request, BastionRules rules, IReadOnlyList<FacilityData> facilities, Func<int, int> roll, int number = 1)
```

#### Parameters

`bastion` [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)

`plan` [BastionPlan](DndMcpAICsharpFun.Features.Bastions.BastionPlan.md)

`request` [BastionTurnRequest](DndMcpAICsharpFun.Features.Bastions.BastionTurnRequest.md)

`rules` [BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)

`facilities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)\>

`roll` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [TurnResult](DndMcpAICsharpFun.Features.Bastions.TurnResult.md)

