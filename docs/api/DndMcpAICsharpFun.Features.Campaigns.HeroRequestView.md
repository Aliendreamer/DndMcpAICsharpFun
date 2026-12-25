# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView"></a> Class HeroRequestView

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

An open request as the DMs see it.

```csharp
public sealed record HeroRequestView : IEquatable<HeroRequestView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroRequestView](DndMcpAICsharpFun.Features.Campaigns.HeroRequestView.md)

#### Implements

[IEquatable<HeroRequestView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView__ctor_System_Int64_System_Int64_System_String_System_DateTime_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_ClassLevel__System_Int32_"></a> HeroRequestView\(long, long, string, DateTime, IReadOnlyList<ClassLevel\>, int\)

An open request as the DMs see it.

```csharp
public HeroRequestView(long UserId, long HeroId, string Name, DateTime CreatedAt, IReadOnlyList<ClassLevel> Classes, int Level)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CreatedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Classes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)\>

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView_Classes"></a> Classes

```csharp
public IReadOnlyList<ClassLevel> Classes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRequestView_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

