# <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero"></a> Class LinkedHero

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero linked to a Bastion, as the pages show it.

```csharp
public sealed record LinkedHero : IEquatable<LinkedHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LinkedHero](DndMcpAICsharpFun.Features.Bastions.LinkedHero.md)

#### Implements

[IEquatable<LinkedHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero__ctor_System_Int64_System_String_System_Int32_System_String_System_Nullable_System_Int64__System_String_"></a> LinkedHero\(long, string, int, string, long?, string?\)

A hero linked to a Bastion, as the pages show it.

```csharp
public LinkedHero(long Id, string Name, int Level, string ClassLine, long? CampaignId, string? Flag = null)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ClassLine` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Flag` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero_CampaignId"></a> CampaignId

```csharp
public long? CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero_ClassLine"></a> ClassLine

```csharp
public string ClassLine { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero_Flag"></a> Flag

```csharp
public string? Flag { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_LinkedHero_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

