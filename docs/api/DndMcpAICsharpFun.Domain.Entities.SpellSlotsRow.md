# <a id="DndMcpAICsharpFun_Domain_Entities_SpellSlotsRow"></a> Class SpellSlotsRow

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellSlotsRow : IEquatable<SpellSlotsRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellSlotsRow](DndMcpAICsharpFun.Domain.Entities.SpellSlotsRow.md)

#### Implements

[IEquatable<SpellSlotsRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellSlotsRow__ctor_System_Int32_System_Collections_Generic_IReadOnlyList_System_Int32__"></a> SpellSlotsRow\(int, IReadOnlyList<int\>\)

```csharp
public SpellSlotsRow(int Level, IReadOnlyList<int> SlotsByLevel)
```

#### Parameters

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SlotsByLevel` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellSlotsRow_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellSlotsRow_SlotsByLevel"></a> SlotsByLevel

```csharp
public IReadOnlyList<int> SlotsByLevel { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

