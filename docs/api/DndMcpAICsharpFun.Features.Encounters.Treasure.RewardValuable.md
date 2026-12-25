# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardValuable"></a> Class RewardValuable

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

Gemstones or art objects of one name, each worth <code class="paramref">Worth</code> gold pieces.

```csharp
public sealed record RewardValuable : IEquatable<RewardValuable>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardValuable](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardValuable.md)

#### Implements

[IEquatable<RewardValuable\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardValuable__ctor_System_String_System_Int32_System_Int32_"></a> RewardValuable\(string, int, int\)

Gemstones or art objects of one name, each worth <code class="paramref">Worth</code> gold pieces.

```csharp
public RewardValuable(string Name, int Worth, int Count)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Worth` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardValuable_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardValuable_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardValuable_Worth"></a> Worth

```csharp
public int Worth { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

