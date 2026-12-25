# <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceRules"></a> Class AttendanceRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the pages show of who is in the session.

```csharp
public static class AttendanceRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttendanceRules](DndMcpAICsharpFun.CompanionUI.Live.AttendanceRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceRules_Colours"></a> Colours

How many avatar colours app.css has (<code>avatar--0</code> and up).

```csharp
public const int Colours = 6
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceRules_Colour_System_Int64_"></a> Colour\(long\)

```csharp
public static int Colour(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceRules_Dot_System_Nullable_DndMcpAICsharpFun_Domain_AttendanceState__System_Boolean_"></a> Dot\(AttendanceState?, bool\)

```csharp
public static AttendanceDot Dot(AttendanceState? state, bool online)
```

#### Parameters

`state` [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)?

`online` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [AttendanceDot](DndMcpAICsharpFun.CompanionUI.Live.AttendanceDot.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceRules_InLine_DndMcpAICsharpFun_Domain_CampaignRole_System_Nullable_DndMcpAICsharpFun_Domain_AttendanceState__"></a> InLine\(CampaignRole, AttendanceState?\)

Who has an avatar: every Player, and a DM who joined. A DM who was taken out stays, so that it can be undone.

```csharp
public static bool InLine(CampaignRole role, AttendanceState? state)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`state` [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceRules_Letter_System_String_"></a> Letter\(string\)

The first letter as shown (a whole text element), upper case.

```csharp
public static string Letter(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceRules_Offer_DndMcpAICsharpFun_Domain_CampaignRole_System_Nullable_DndMcpAICsharpFun_Domain_AttendanceState__"></a> Offer\(CampaignRole, AttendanceState?\)

```csharp
public static JoinOffer Offer(CampaignRole role, AttendanceState? state)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`state` [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)?

#### Returns

 [JoinOffer](DndMcpAICsharpFun.CompanionUI.Live.JoinOffer.md)

