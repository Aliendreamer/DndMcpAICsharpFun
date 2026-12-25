# <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogTexts"></a> Class CampaignLogTexts

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The words of the campaign's log, shared by the log and the session journal.

```csharp
public static class CampaignLogTexts
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignLogTexts](DndMcpAICsharpFun.Features.Campaigns.CampaignLogTexts.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogTexts_Counted_System_Int32_System_String_"></a> Counted\(int, string\)

"1 round", "2 rounds".

```csharp
public static string Counted(int n, string word)
```

#### Parameters

`n` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`word` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogTexts_Read_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> Read\(CampaignLogEntry\)

Null for a malformed or partial entry: it is left out rather than allowed to break the page.

```csharp
public static LogText? Read(CampaignLogEntry e)
```

#### Parameters

`e` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [LogText](DndMcpAICsharpFun.Features.Campaigns.LogText.md)?

