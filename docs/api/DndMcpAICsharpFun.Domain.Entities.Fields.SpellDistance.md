# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDistance"></a> Class SpellDistance

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellDistance : IEquatable<SpellDistance>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellDistance](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDistance.md)

#### Implements

[IEquatable<SpellDistance\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDistance__ctor_System_String_System_Nullable_System_Int32__"></a> SpellDistance\(string, int?\)

```csharp
public SpellDistance(string Type, int? Amount = null)
```

#### Parameters

`Type` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDistance_Amount"></a> Amount

```csharp
public int? Amount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDistance_Type"></a> Type

```csharp
public string Type { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

