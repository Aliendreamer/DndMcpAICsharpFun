# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCount"></a> Class MonsterCount

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A monster and how many copies of it appear in a flat encounter list (display side).

```csharp
public sealed record MonsterCount : IEquatable<MonsterCount>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterCount](DndMcpAICsharpFun.Features.Encounters.MonsterCount.md)

#### Implements

[IEquatable<MonsterCount\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCount__ctor_DndMcpAICsharpFun_Features_Encounters_MonsterRef_System_Int32_"></a> MonsterCount\(MonsterRef, int\)

A monster and how many copies of it appear in a flat encounter list (display side).

```csharp
public MonsterCount(MonsterRef Monster, int Count)
```

#### Parameters

`Monster` [MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCount_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCount_Monster"></a> Monster

```csharp
public MonsterRef Monster { get; init; }
```

#### Property Value

 [MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)

