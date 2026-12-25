# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestResult"></a> Class PartyRestResult

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

Who of a party call rested (or has the rest open), and who did not and why.

```csharp
public sealed record PartyRestResult : IEquatable<PartyRestResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyRestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestResult.md)

#### Implements

[IEquatable<PartyRestResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestResult__ctor_System_Collections_Generic_IReadOnlyList_System_Int64__System_Collections_Generic_IReadOnlyList_System_ValueTuple_System_Int64_System_String_DndMcpAICsharpFun_Features_Campaigns_Rests_RestRefusal___"></a> PartyRestResult\(IReadOnlyList<long\>, IReadOnlyList<\(long HeroId, string Name, RestRefusal Reason\)\>\)

Who of a party call rested (or has the rest open), and who did not and why.

```csharp
public PartyRestResult(IReadOnlyList<long> Rested, IReadOnlyList<(long HeroId, string Name, RestRefusal Reason)> NotRested)
```

#### Parameters

`Rested` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`NotRested` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([long](https://learn.microsoft.com/dotnet/api/system.int64) [HeroId](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.heroid), [string](https://learn.microsoft.com/dotnet/api/system.string) [Name](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.name), [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md) [Reason](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.reason)\)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestResult_NotRested"></a> NotRested

```csharp
public IReadOnlyList<(long HeroId, string Name, RestRefusal Reason)> NotRested { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([long](https://learn.microsoft.com/dotnet/api/system.int64) [HeroId](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.heroid), [string](https://learn.microsoft.com/dotnet/api/system.string) [Name](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.name), [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md) [Reason](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.reason)\)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestResult_Rested"></a> Rested

```csharp
public IReadOnlyList<long> Rested { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestResult_UnknownDice"></a> UnknownDice

Rested heroes with spent dice and a class whose Hit Die is not known, so some may not have come back.

```csharp
public IReadOnlyList<(long HeroId, string Name, IReadOnlyList<string> Classes)> UnknownDice { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([long](https://learn.microsoft.com/dotnet/api/system.int64) [HeroId](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,system.collections.generic.ireadonlylist\-system.string\-\-.heroid), [string](https://learn.microsoft.com/dotnet/api/system.string) [Name](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,system.collections.generic.ireadonlylist\-system.string\-\-.name), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\> [Classes](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int64,system.string,system.collections.generic.ireadonlylist\-system.string\-\-.classes)\)\>

