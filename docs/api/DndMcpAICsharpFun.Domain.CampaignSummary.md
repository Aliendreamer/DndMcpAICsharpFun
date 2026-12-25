# <a id="DndMcpAICsharpFun_Domain_CampaignSummary"></a> Class CampaignSummary

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CampaignSummary : IEquatable<CampaignSummary>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)

#### Implements

[IEquatable<CampaignSummary\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_CampaignSummary__ctor_System_Int64_System_Int64_System_String_System_String_System_DateTime_System_Int32_"></a> CampaignSummary\(long, long, string, string, DateTime, int\)

```csharp
public CampaignSummary(long Id, long UserId, string Name, string Description, DateTime CreatedAt, int HeroCount)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CreatedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`HeroCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_CampaignSummary_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_CampaignSummary_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CampaignSummary_HeroCount"></a> HeroCount

```csharp
public int HeroCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CampaignSummary_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignSummary_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CampaignSummary_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

