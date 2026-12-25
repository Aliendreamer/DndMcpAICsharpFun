# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellTime"></a> Class SpellTime

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellTime : IEquatable<SpellTime>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellTime](DndMcpAICsharpFun.Domain.Entities.Fields.SpellTime.md)

#### Implements

[IEquatable<SpellTime\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellTime__ctor_System_Int32_System_String_System_String_"></a> SpellTime\(int, string, string?\)

```csharp
public SpellTime(int Number, string Unit, string? Condition = null)
```

#### Parameters

`Number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Unit` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Condition` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellTime_Condition"></a> Condition

```csharp
public string? Condition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellTime_Number"></a> Number

```csharp
public int Number { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellTime_Unit"></a> Unit

```csharp
public string Unit { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

