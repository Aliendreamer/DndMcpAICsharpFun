# <a id="DndMcpAICsharpFun_Features_Combat_Live_ITableNotifier"></a> Interface ITableNotifier

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Tells the table actors that a campaign's rows changed outside the fight. Never starts an actor.

```csharp
public interface ITableNotifier
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ITableNotifier_CampaignRowsChanged_System_Int64_"></a> CampaignRowsChanged\(long\)

```csharp
void CampaignRowsChanged(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

