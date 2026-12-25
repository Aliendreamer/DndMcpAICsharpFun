# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_Attendance"></a> Class Attendance

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

The session that takes people now, and the Owner, Co-DMs and Players: DMs first, then by name.

```csharp
public sealed record Attendance : IEquatable<Attendance>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Attendance](DndMcpAICsharpFun.Features.Campaigns.Sessions.Attendance.md)

#### Implements

[IEquatable<Attendance\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_Attendance__ctor_DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson__"></a> Attendance\(SessionView, IReadOnlyList<AttendingPerson\>\)

The session that takes people now, and the Owner, Co-DMs and Players: DMs first, then by name.

```csharp
public Attendance(SessionView Session, IReadOnlyList<AttendingPerson> People)
```

#### Parameters

`Session` [SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)

`People` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AttendingPerson](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingPerson.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_Attendance_People"></a> People

```csharp
public IReadOnlyList<AttendingPerson> People { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AttendingPerson](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingPerson.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_Attendance_Session"></a> Session

```csharp
public SessionView Session { get; init; }
```

#### Property Value

 [SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)

