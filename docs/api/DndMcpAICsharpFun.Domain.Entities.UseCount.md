# <a id="DndMcpAICsharpFun_Domain_Entities_UseCount"></a> Class UseCount

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Sum of the parts that are set, at least <code class="paramref">Least</code>. <code class="paramref">Column</code> is a column of
the class's level table; <code class="paramref">ByLevel</code> is level reached to number.

```csharp
public sealed record UseCount : IEquatable<UseCount>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UseCount](DndMcpAICsharpFun.Domain.Entities.UseCount.md)

#### Implements

[IEquatable<UseCount\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount__ctor_System_Int32_System_String_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32__System_String_System_Int32_"></a> UseCount\(int, string?, int, int, IReadOnlyDictionary<int, int\>?, string?, int\)

Sum of the parts that are set, at least <code class="paramref">Least</code>. <code class="paramref">Column</code> is a column of
the class's level table; <code class="paramref">ByLevel</code> is level reached to number.

```csharp
public UseCount(int Number = 0, string? Ability = null, int Proficiency = 0, int PerLevel = 0, IReadOnlyDictionary<int, int>? ByLevel = null, string? Column = null, int Least = 1)
```

#### Parameters

`Number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Ability` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Proficiency` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PerLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ByLevel` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`Column` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Least` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount_Ability"></a> Ability

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Ability { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount_ByLevel"></a> ByLevel

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyDictionary<int, int>? ByLevel { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount_Column"></a> Column

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Column { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount_Least"></a> Least

```csharp
public int Least { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount_Number"></a> Number

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Number { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount_PerLevel"></a> PerLevel

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int PerLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_UseCount_Proficiency"></a> Proficiency

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Proficiency { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

