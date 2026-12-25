# <a id="DndMcpAICsharpFun_Domain_RolledHitDie"></a> Class RolledHitDie

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One Hit Die rolled in a short rest: its size, the face, and the hit points that really came of it.

```csharp
public sealed record RolledHitDie : IEquatable<RolledHitDie>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RolledHitDie](DndMcpAICsharpFun.Domain.RolledHitDie.md)

#### Implements

[IEquatable<RolledHitDie\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_RolledHitDie__ctor_System_Int32_System_Int32_System_Int32_"></a> RolledHitDie\(int, int, int\)

One Hit Die rolled in a short rest: its size, the face, and the hit points that really came of it.

```csharp
public RolledHitDie(int Size, int Face, int Gained)
```

#### Parameters

`Size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Gained` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_RolledHitDie_Face"></a> Face

```csharp
public int Face { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_RolledHitDie_Gained"></a> Gained

```csharp
public int Gained { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_RolledHitDie_Size"></a> Size

```csharp
public int Size { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

