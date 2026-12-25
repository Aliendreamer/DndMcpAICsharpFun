# <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo"></a> Class SpeciesInfo

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A species (or subrace) as the corpus has it: fixed ability bonuses, a "choose" block, and grants.
<code>ChooseAmounts</code> holds the bonus of each pick (1,1 for "+1 to two others"; 2,1 for a weighted block).

```csharp
public sealed record SpeciesInfo : IEquatable<SpeciesInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpeciesInfo](DndMcpAICsharpFun.Features.LevelUp.SpeciesInfo.md)

#### Implements

[IEquatable<SpeciesInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo__ctor_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Int32__System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_LevelUp_OpenGrant__System_Nullable_System_Int32__"></a> SpeciesInfo\(string, IReadOnlyDictionary<string, int\>, IReadOnlyList<int\>, IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<OpenGrant\>?, int?\)

A species (or subrace) as the corpus has it: fixed ability bonuses, a "choose" block, and grants.
<code>ChooseAmounts</code> holds the bonus of each pick (1,1 for "+1 to two others"; 2,1 for a weighted block).

```csharp
public SpeciesInfo(string Name, IReadOnlyDictionary<string, int> FixedIncreases, IReadOnlyList<int> ChooseAmounts, IReadOnlyList<string> ChooseFrom, IReadOnlyList<string> Languages, IReadOnlyList<string> Skills, IReadOnlyList<string> Traits, IReadOnlyList<OpenGrant>? Open = null, int? Speed = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FixedIncreases` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ChooseAmounts` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ChooseFrom` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Languages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Skills` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Traits` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Open` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)\>?

`Speed` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_ChooseAmounts"></a> ChooseAmounts

```csharp
public IReadOnlyList<int> ChooseAmounts { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_ChooseCount"></a> ChooseCount

```csharp
public int ChooseCount { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_ChooseFrom"></a> ChooseFrom

```csharp
public IReadOnlyList<string> ChooseFrom { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_FixedIncreases"></a> FixedIncreases

```csharp
public IReadOnlyDictionary<string, int> FixedIncreases { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_Languages"></a> Languages

```csharp
public IReadOnlyList<string> Languages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_Open"></a> Open

```csharp
public IReadOnlyList<OpenGrant>? Open { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_OpenGrants"></a> OpenGrants

```csharp
public IReadOnlyList<OpenGrant> OpenGrants { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_Skills"></a> Skills

```csharp
public IReadOnlyList<string> Skills { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_Speed"></a> Speed

```csharp
public int? Speed { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpeciesInfo_Traits"></a> Traits

```csharp
public IReadOnlyList<string> Traits { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

