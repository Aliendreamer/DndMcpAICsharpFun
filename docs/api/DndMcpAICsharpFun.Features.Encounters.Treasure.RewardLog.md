# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLog"></a> Class RewardLog

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

A given reward in words. Pure.

```csharp
public static class RewardLog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardLog](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLog_Read_System_String_"></a> Read\(string\)

Null, or an exception as the other log payloads throw, when the entry can't be read.

```csharp
public static LogText? Read(string payloadJson)
```

#### Parameters

`payloadJson` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [LogText](DndMcpAICsharpFun.Features.Campaigns.LogText.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLog_Text_DndMcpAICsharpFun_Domain_Coins_"></a> Text\(Coins\)

"51 gp 3 sp", the most valuable first.

```csharp
public static string Text(Coins coins)
```

#### Parameters

`coins` [Coins](DndMcpAICsharpFun.Domain.Coins.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

