# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions"></a> Class LongRestOptions

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

What the player decides about a long rest. `HitDice` (size to number) replaces the largest
first; `AteAndDrank` counts in 2014 only.

```csharp
public sealed record LongRestOptions : IEquatable<LongRestOptions>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

#### Implements

[IEquatable<LongRestOptions\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions__ctor_System_Boolean_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32__"></a> LongRestOptions\(bool, IReadOnlyDictionary<int, int\>?\)

What the player decides about a long rest. `HitDice` (size to number) replaces the largest
first; `AteAndDrank` counts in 2014 only.

```csharp
public LongRestOptions(bool AteAndDrank = true, IReadOnlyDictionary<int, int>? HitDice = null)
```

#### Parameters

`AteAndDrank` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`HitDice` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_AteAndDrank"></a> AteAndDrank

```csharp
public bool AteAndDrank { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_HitDice"></a> HitDice

```csharp
public IReadOnlyDictionary<int, int>? HitDice { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

