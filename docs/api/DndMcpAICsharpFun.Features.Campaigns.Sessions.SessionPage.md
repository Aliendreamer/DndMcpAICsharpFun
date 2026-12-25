# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionPage"></a> Class SessionPage

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of sessions, newest first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public sealed record SessionPage : IEquatable<SessionPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionPage](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionPage.md)

#### Implements

[IEquatable<SessionPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView__System_Boolean_"></a> SessionPage\(IReadOnlyList<SessionView\>, bool\)

One page of sessions, newest first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public SessionPage(IReadOnlyList<SessionView> Sessions, bool HasOlder)
```

#### Parameters

`Sessions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)\>

`HasOlder` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionPage_HasOlder"></a> HasOlder

```csharp
public bool HasOlder { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionPage_Sessions"></a> Sessions

```csharp
public IReadOnlyList<SessionView> Sessions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)\>

