# <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionsOnRoll"></a> Class ConditionsOnRoll

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

The conditions that change a roll, by name. Advantage and disadvantage together cancel; any entry in
<code class="paramref">Fails</code> means the save fails without dice.

```csharp
public sealed record ConditionsOnRoll : IEquatable<ConditionsOnRoll>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ConditionsOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ConditionsOnRoll.md)

#### Implements

[IEquatable<ConditionsOnRoll\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionsOnRoll__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__"></a> ConditionsOnRoll\(IReadOnlyList<Condition\>, IReadOnlyList<Condition\>, IReadOnlyList<Condition\>\)

The conditions that change a roll, by name. Advantage and disadvantage together cancel; any entry in
<code class="paramref">Fails</code> means the save fails without dice.

```csharp
public ConditionsOnRoll(IReadOnlyList<Condition> Advantage, IReadOnlyList<Condition> Disadvantage, IReadOnlyList<Condition> Fails)
```

#### Parameters

`Advantage` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`Disadvantage` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`Fails` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionsOnRoll_Advantage"></a> Advantage

```csharp
public IReadOnlyList<Condition> Advantage { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionsOnRoll_Disadvantage"></a> Disadvantage

```csharp
public IReadOnlyList<Condition> Disadvantage { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionsOnRoll_Fails"></a> Fails

```csharp
public IReadOnlyList<Condition> Fails { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

