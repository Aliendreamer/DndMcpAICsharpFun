# <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds"></a> Class FightOdds

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Many simulated fights of the same encounter: how often each side won, the average length of a party win and how
often each hero went down (each as a share of `Runs`).

```csharp
public sealed record FightOdds : IEquatable<FightOdds>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightOdds](DndMcpAICsharpFun.Features.Encounters.FightOdds.md)

#### Implements

[IEquatable<FightOdds\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds__ctor_System_Int32_System_Int32_System_Int32_System_Int32_System_Nullable_System_Double__System_Collections_Generic_IReadOnlyList_System_ValueTuple_System_String_System_Int32___"></a> FightOdds\(int, int, int, int, double?, IReadOnlyList<\(string Hero, int Downs\)\>\)

Many simulated fights of the same encounter: how often each side won, the average length of a party win and how
often each hero went down (each as a share of `Runs`).

```csharp
public FightOdds(int Runs, int PartyWins, int MonsterWins, int Undecided, double? AverageWinRounds, IReadOnlyList<(string Hero, int Downs)> HeroDowns)
```

#### Parameters

`Runs` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PartyWins` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`MonsterWins` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Undecided` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AverageWinRounds` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`HeroDowns` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Hero](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.hero), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Downs](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.downs)\)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_AverageWinRounds"></a> AverageWinRounds

```csharp
public double? AverageWinRounds { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_DownText"></a> DownText

```csharp
public string DownText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_HeroDowns"></a> HeroDowns

```csharp
public IReadOnlyList<(string Hero, int Downs)> HeroDowns { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Hero](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.hero), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Downs](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.downs)\)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_MonsterWins"></a> MonsterWins

```csharp
public int MonsterWins { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_PartyWins"></a> PartyWins

```csharp
public int PartyWins { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_ResultText"></a> ResultText

```csharp
public string ResultText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_Runs"></a> Runs

```csharp
public int Runs { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightOdds_Undecided"></a> Undecided

```csharp
public int Undecided { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

