# <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDraw"></a> Class TreasureDraw

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

So many rolls on the table with the key <code class="paramref">Table</code>.

```csharp
public sealed record TreasureDraw : IEquatable<TreasureDraw>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TreasureDraw](DndMcpAICsharpFun.Domain.Entities.TreasureDraw.md)

#### Implements

[IEquatable<TreasureDraw\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDraw__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_TreasureDice_"></a> TreasureDraw\(string, TreasureDice\)

So many rolls on the table with the key <code class="paramref">Table</code>.

```csharp
public TreasureDraw(string Table, TreasureDice Amount)
```

#### Parameters

`Table` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Amount` [TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDraw_Amount"></a> Amount

```csharp
public TreasureDice Amount { get; init; }
```

#### Property Value

 [TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDraw_Table"></a> Table

```csharp
public string Table { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

