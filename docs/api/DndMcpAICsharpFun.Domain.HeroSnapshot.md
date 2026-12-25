# <a id="DndMcpAICsharpFun_Domain_HeroSnapshot"></a> Class HeroSnapshot

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroSnapshot : IEquatable<HeroSnapshot>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)

#### Implements

[IEquatable<HeroSnapshot\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot__ctor_System_Int64_System_Int64_System_Int32_System_String_System_Int32_System_DateTime_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> HeroSnapshot\(long, long, int, string, int, DateTime, CharacterSheet\)

```csharp
public HeroSnapshot(long Id, long HeroId, int SessionNumber, string SessionLabel, int Level, DateTime CreatedAt, CharacterSheet Sheet)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`SessionNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SessionLabel` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CreatedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

## Properties

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot_SessionLabel"></a> SessionLabel

```csharp
public string SessionLabel { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot_SessionNumber"></a> SessionNumber

```csharp
public int SessionNumber { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_HeroSnapshot_Sheet"></a> Sheet

```csharp
public CharacterSheet Sheet { get; init; }
```

#### Property Value

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

