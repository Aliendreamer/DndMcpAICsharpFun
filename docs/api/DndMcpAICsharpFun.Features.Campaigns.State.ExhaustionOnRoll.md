# <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionOnRoll"></a> Class ExhaustionOnRoll

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

What exhaustion does to a d20 roll: 2014 gives <code class="paramref">Disadvantage</code>, 2024 takes
<code class="paramref">Penalty</code> (a positive number) off the total.

```csharp
public sealed record ExhaustionOnRoll : IEquatable<ExhaustionOnRoll>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExhaustionOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ExhaustionOnRoll.md)

#### Implements

[IEquatable<ExhaustionOnRoll\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionOnRoll__ctor_System_Int32_System_Boolean_System_Int32_"></a> ExhaustionOnRoll\(int, bool, int\)

What exhaustion does to a d20 roll: 2014 gives <code class="paramref">Disadvantage</code>, 2024 takes
<code class="paramref">Penalty</code> (a positive number) off the total.

```csharp
public ExhaustionOnRoll(int Level, bool Disadvantage, int Penalty)
```

#### Parameters

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Disadvantage` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Penalty` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionOnRoll_Disadvantage"></a> Disadvantage

```csharp
public bool Disadvantage { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionOnRoll_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionOnRoll_Penalty"></a> Penalty

```csharp
public int Penalty { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

