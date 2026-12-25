# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson"></a> Class AttendingPerson

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

Someone who plays in the campaign; <code class="paramref">State</code> is null while they have not answered.

```csharp
public sealed record AttendingPerson : IEquatable<AttendingPerson>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttendingPerson](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingPerson.md)

#### Implements

[IEquatable<AttendingPerson\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson__ctor_System_Int64_System_String_DndMcpAICsharpFun_Domain_CampaignRole_System_Nullable_DndMcpAICsharpFun_Domain_AttendanceState__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingHero__"></a> AttendingPerson\(long, string, CampaignRole, AttendanceState?, IReadOnlyList<AttendingHero\>\)

Someone who plays in the campaign; <code class="paramref">State</code> is null while they have not answered.

```csharp
public AttendingPerson(long UserId, string Name, CampaignRole Role, AttendanceState? State, IReadOnlyList<AttendingHero> Heroes)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`State` [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)?

`Heroes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AttendingHero](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingHero.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson_Heroes"></a> Heroes

```csharp
public IReadOnlyList<AttendingHero> Heroes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AttendingHero](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingHero.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson_Role"></a> Role

```csharp
public CampaignRole Role { get; init; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson_State"></a> State

```csharp
public AttendanceState? State { get; init; }
```

#### Property Value

 [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingPerson_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

