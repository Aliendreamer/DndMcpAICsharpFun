# <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText"></a> Class AttendanceText

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The words of who joins a session.

```csharp
public static class AttendanceText
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttendanceText](DndMcpAICsharpFun.CompanionUI.Live.AttendanceText.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Close"></a> Close

```csharp
public const string Close = "Close"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Failed"></a> Failed

```csharp
public const string Failed = "Could not save. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Join"></a> Join

```csharp
public const string Join = "Join"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_LineLabel"></a> LineLabel

```csharp
public const string LineLabel = "Who is in this session"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_NobodyJoined"></a> NobodyJoined

```csharp
public const string NobodyJoined = "No hero has joined yet."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_NotAllowed"></a> NotAllowed

```csharp
public const string NotAllowed = "You can't change that."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_NotToday"></a> NotToday

```csharp
public const string NotToday = "Not today"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_PutIn"></a> PutIn

```csharp
public const string PutIn = "Put in"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_SessionGone"></a> SessionGone

```csharp
public const string SessionGone = "That session has ended."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_TakeOut"></a> TakeOut

```csharp
public const string TakeOut = "Take out"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_YouAreIn"></a> YouAreIn

```csharp
public const string YouAreIn = "You're in this session."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_YouAreTakenOut"></a> YouAreTakenOut

```csharp
public const string YouAreTakenOut = "The DM marked you as not in this session."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Away_System_Nullable_DndMcpAICsharpFun_Domain_AttendanceState__"></a> Away\(AttendanceState?\)

The line under the name of someone who is not in the session; null for who is.

```csharp
public static string? Away(AttendanceState? state)
```

#### Parameters

`state` [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_JoinWith_System_String_"></a> JoinWith\(string\)

```csharp
public static string JoinWith(string hero)
```

#### Parameters

`hero` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Joining_System_Collections_Generic_IEnumerable_System_String__"></a> Joining\(IEnumerable<string\>\)

```csharp
public static string Joining(IEnumerable<string> heroes)
```

#### Parameters

`heroes` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Refusal_DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceResult_"></a> Refusal\(AttendanceResult\)

The sentence of a refused save; null when it was saved.

```csharp
public static string? Refusal(AttendanceResult result)
```

#### Parameters

`result` [AttendanceResult](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceResult.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Running_DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView_"></a> Running\(SessionView\)

```csharp
public static string Running(SessionView session)
```

#### Parameters

`session` [SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AttendanceText_Status_System_Nullable_DndMcpAICsharpFun_Domain_AttendanceState__System_Boolean_"></a> Status\(AttendanceState?, bool\)

The state in words, for a screen reader.

```csharp
public static string Status(AttendanceState? state, bool online)
```

#### Parameters

`state` [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)?

`online` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

