# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_HitDice"></a> Class HitDice

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HitDice : IEquatable<HitDice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HitDice](DndMcpAICsharpFun.Domain.Entities.Fields.HitDice.md)

#### Implements

[IEquatable<HitDice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_HitDice__ctor_System_Int32_System_Int32_"></a> HitDice\(int, int\)

```csharp
public HitDice(int Number, int Faces)
```

#### Parameters

`Number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Faces` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_HitDice_Faces"></a> Faces

```csharp
[JsonPropertyName("faces")]
public int Faces { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_HitDice_Number"></a> Number

```csharp
[JsonPropertyName("number")]
public int Number { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

