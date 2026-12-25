# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_StartWait"></a> Class HeroStep.StartWait

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

The special use that empties the counter for a while. <code class="paramref">Rests</code> is what the server rolled
for a wait in long rests; what a caller puts there is replaced.

```csharp
public sealed record HeroStep.StartWait : HeroStep, IEquatable<HeroStep>, IEquatable<HeroStep.StartWait>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md) ← 
[HeroStep.StartWait](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.StartWait.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroStep.StartWait\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[HeroStep.WaitsForFight](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md\#DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_WaitsForFight), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_StartWait__ctor_System_String_System_Int32_"></a> StartWait\(string, int\)

The special use that empties the counter for a while. <code class="paramref">Rests</code> is what the server rolled
for a wait in long rests; what a caller puts there is replaced.

```csharp
public StartWait(string Key, int Rests = 0)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Rests` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_StartWait_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_StartWait_Rests"></a> Rests

```csharp
public int Rests { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

