# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellRange"></a> Class SpellRange

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellRange : IEquatable<SpellRange>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellRange](DndMcpAICsharpFun.Domain.Entities.Fields.SpellRange.md)

#### Implements

[IEquatable<SpellRange\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellRange__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_Fields_SpellDistance_"></a> SpellRange\(string, SpellDistance?\)

```csharp
public SpellRange(string Type, SpellDistance? Distance = null)
```

#### Parameters

`Type` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Distance` [SpellDistance](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDistance.md)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellRange_Distance"></a> Distance

```csharp
public SpellDistance? Distance { get; init; }
```

#### Property Value

 [SpellDistance](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDistance.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellRange_Type"></a> Type

```csharp
public string Type { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

