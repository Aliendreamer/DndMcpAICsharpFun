# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingHero"></a> Class AttendingHero

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero of a person; <code class="paramref">InSession</code> when it was chosen and its owner joined.

```csharp
public sealed record AttendingHero : IEquatable<AttendingHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttendingHero](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingHero.md)

#### Implements

[IEquatable<AttendingHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingHero__ctor_System_Int64_System_String_System_Boolean_"></a> AttendingHero\(long, string, bool\)

A hero of a person; <code class="paramref">InSession</code> when it was chosen and its owner joined.

```csharp
public AttendingHero(long HeroId, string Name, bool InSession)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`InSession` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingHero_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingHero_InSession"></a> InSession

```csharp
public bool InSession { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendingHero_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

