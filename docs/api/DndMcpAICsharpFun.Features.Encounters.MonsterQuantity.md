# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterQuantity"></a> Class MonsterQuantity

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A caller-supplied monster name plus how many of it to include (rate side).

```csharp
public sealed record MonsterQuantity : IEquatable<MonsterQuantity>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterQuantity](DndMcpAICsharpFun.Features.Encounters.MonsterQuantity.md)

#### Implements

[IEquatable<MonsterQuantity\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterQuantity__ctor_System_String_System_Int32_"></a> MonsterQuantity\(string, int\)

A caller-supplied monster name plus how many of it to include (rate side).

```csharp
public MonsterQuantity(string Name, int Quantity)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Quantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterQuantity_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterQuantity_Quantity"></a> Quantity

```csharp
public int Quantity { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

