# <a id="DndMcpAICsharpFun_Domain_Entities_PactSlotRow"></a> Class PactSlotRow

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PactSlotRow : IEquatable<PactSlotRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PactSlotRow](DndMcpAICsharpFun.Domain.Entities.PactSlotRow.md)

#### Implements

[IEquatable<PactSlotRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_PactSlotRow__ctor_System_Int32_System_Int32_System_Int32_"></a> PactSlotRow\(int, int, int\)

```csharp
public PactSlotRow(int Level, int Slots, int SlotLevel)
```

#### Parameters

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Slots` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SlotLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_PactSlotRow_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_PactSlotRow_SlotLevel"></a> SlotLevel

```csharp
public int SlotLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_PactSlotRow_Slots"></a> Slots

```csharp
public int Slots { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

