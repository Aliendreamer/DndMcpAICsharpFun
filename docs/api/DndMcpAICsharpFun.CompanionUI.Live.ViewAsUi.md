# <a id="DndMcpAICsharpFun_CompanionUI_Live_ViewAsUi"></a> Class ViewAsUi

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The fixed texts of the look-only view: the banner, the user's notice and the recent-views reason.

```csharp
public static class ViewAsUi
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewAsUi](DndMcpAICsharpFun.CompanionUI.Live.ViewAsUi.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_ViewAsUi_BannerText_System_String_"></a> BannerText\(string\)

```csharp
public static string BannerText(string username)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_ViewAsUi_NoticeText_System_DateTimeOffset_"></a> NoticeText\(DateTimeOffset\)

```csharp
public static string NoticeText(DateTimeOffset at)
```

#### Parameters

`at` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_ViewAsUi_ReasonText_System_Nullable_DndMcpAICsharpFun_Domain_ViewEndReason__"></a> ReasonText\(ViewEndReason?\)

```csharp
public static string ReasonText(ViewEndReason? reason)
```

#### Parameters

`reason` [ViewEndReason](DndMcpAICsharpFun.Domain.ViewEndReason.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

