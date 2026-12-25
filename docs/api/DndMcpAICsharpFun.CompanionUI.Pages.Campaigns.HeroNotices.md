# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNotices"></a> Class HeroNotices

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The one-line notices a page can be sent with a query flag, so a redirect can still say what happened.

```csharp
public static class HeroNotices
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNotices](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNotices.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNotices_CampaignIgnoredText"></a> CampaignIgnoredText

```csharp
public const string CampaignIgnoredText = "That campaign can't take a new hero from you, so this hero will be a practice hero."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNotices_JoinFailedKey"></a> JoinFailedKey

```csharp
public const string JoinFailedKey = "joinfailed"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNotices_JoinFailedText"></a> JoinFailedText

```csharp
public const string JoinFailedText = "Your hero was saved as a practice hero; it couldn't join the campaign."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNotices_PlaceInFightKey"></a> PlaceInFightKey

```csharp
public const string PlaceInFightKey = "infight"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNotices_PlaceInFightText"></a> PlaceInFightText

```csharp
public const string PlaceInFightText = "A fight is running: your hero was saved as a practice hero. Pick it in the campaign after the fight."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNotices_TextFor_System_String_"></a> TextFor\(string?\)

```csharp
public static string? TextFor(string? key)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

