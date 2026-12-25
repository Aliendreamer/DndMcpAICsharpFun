# <a id="DndMcpAICsharpFun_Domain_Entities_UsesBack"></a> Class UsesBack

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

What a rest gives back: all, or a number.

```csharp
public sealed record UsesBack : IEquatable<UsesBack>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

#### Implements

[IEquatable<UsesBack\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_UsesBack__ctor_System_Boolean_System_Int32_"></a> UsesBack\(bool, int\)

What a rest gives back: all, or a number.

```csharp
public UsesBack(bool All = false, int Number = 0)
```

#### Parameters

`All` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_UsesBack_All"></a> All

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public bool All { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_UsesBack_Number"></a> Number

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Number { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

