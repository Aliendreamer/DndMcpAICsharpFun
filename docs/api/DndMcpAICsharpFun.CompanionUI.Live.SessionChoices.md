# <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoices"></a> Class SessionChoices

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The sessions a "Session" select offers: the newest page, the open one, and the one the edited row is in. Empty (no
select) when the campaign has none.

```csharp
public sealed record SessionChoices : IEquatable<SessionChoices>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionChoices](DndMcpAICsharpFun.CompanionUI.Live.SessionChoices.md)

#### Implements

[IEquatable<SessionChoices\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoices__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView__System_Nullable_System_Int64__"></a> SessionChoices\(IReadOnlyList<SessionView\>, long?\)

The sessions a "Session" select offers: the newest page, the open one, and the one the edited row is in. Empty (no
select) when the campaign has none.

```csharp
public SessionChoices(IReadOnlyList<SessionView> Sessions, long? OpenId)
```

#### Parameters

`Sessions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)\>

`OpenId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoices_Empty"></a> Empty

```csharp
public static readonly SessionChoices Empty
```

#### Field Value

 [SessionChoices](DndMcpAICsharpFun.CompanionUI.Live.SessionChoices.md)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoices_OpenId"></a> OpenId

```csharp
public long? OpenId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoices_Sessions"></a> Sessions

```csharp
public IReadOnlyList<SessionView> Sessions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)\>

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoices_Has_System_Nullable_System_Int64__"></a> Has\(long?\)

```csharp
public bool Has(long? id)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoices_ReadAsync_DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_System_Int64_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> ReadAsync\(SessionRepository, long, long?, CancellationToken\)

```csharp
public static Task<SessionChoices> ReadAsync(SessionRepository repo, long campaignId, long? also, CancellationToken ct)
```

#### Parameters

`repo` [SessionRepository](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionRepository.md)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`also` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionChoices](DndMcpAICsharpFun.CompanionUI.Live.SessionChoices.md)\>

