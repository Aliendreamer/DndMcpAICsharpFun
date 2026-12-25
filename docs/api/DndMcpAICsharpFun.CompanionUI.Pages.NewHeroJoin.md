# <a id="DndMcpAICsharpFun_CompanionUI_Pages_NewHeroJoin"></a> Class NewHeroJoin

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages](DndMcpAICsharpFun.CompanionUI.Pages.md)  
Assembly: DndMcpAICsharpFun.dll  

Where a hero just created for a campaign goes: into it, to the DM as a request, or to its practice page.

```csharp
public static class NewHeroJoin
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewHeroJoin](DndMcpAICsharpFun.CompanionUI.Pages.NewHeroJoin.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_NewHeroJoin_DestinationAsync_System_Int64_System_Int64_System_Func_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Campaigns_HeroPlace___System_Func_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Campaigns_MoveResult___System_Func_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Campaigns_HeroChangeResult___"></a> DestinationAsync\(long, long, Func<Task<HeroPlace\>\>, Func<Task<MoveResult\>\>, Func<Task<HeroChangeResult\>\>\)

```csharp
public static Task<string> DestinationAsync(long campaignId, long heroId, Func<Task<HeroPlace>> place, Func<Task<MoveResult>> move, Func<Task<HeroChangeResult>> ask)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`place` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPlace](DndMcpAICsharpFun.Features.Campaigns.HeroPlace.md)\>\>

`move` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MoveResult](DndMcpAICsharpFun.Features.Campaigns.MoveResult.md)\>\>

`ask` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_NewHeroJoin_Practice_System_Int64_System_String_"></a> Practice\(long, string\)

```csharp
public static string Practice(long heroId, string notice)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`notice` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

