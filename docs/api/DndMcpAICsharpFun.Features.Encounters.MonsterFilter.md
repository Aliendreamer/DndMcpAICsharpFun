# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterFilter"></a> Class MonsterFilter

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The pure filters of the monster picker: environment, CR range and name, always sorted by CR then name.

```csharp
public static class MonsterFilter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterFilter](DndMcpAICsharpFun.Features.Encounters.MonsterFilter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterFilter_CrSteps"></a> CrSteps

The challenge ratings of the range selects: 0, 1/8, 1/4, 1/2, then 1 to 30.

```csharp
public static readonly IReadOnlyList<double> CrSteps
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[double](https://learn.microsoft.com/dotnet/api/system.double)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterFilter_Apply_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Encounters_MonsterRef__System_String_System_Nullable_System_Double__System_Nullable_System_Double__System_String_System_String_"></a> Apply\(IEnumerable<MonsterRef\>, string?, double?, double?, string?, string?\)

The monsters matching every filter that is set: an environment (empty or null is Any), a CR range
(inclusive, either end open) and a name text (every word of it must start a word of the name or be inside it).

```csharp
public static IReadOnlyList<MonsterRef> Apply(IEnumerable<MonsterRef> monsters, string? environment, double? crMin, double? crMax, string? name, string? creatureType = null)
```

#### Parameters

`monsters` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

`environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`crMin` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`crMax` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`creatureType` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterFilter_Distinct_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Encounters_MonsterRef__"></a> Distinct\(IEnumerable<MonsterRef\>\)

One entry per name and CR (the same creature printed in several books), sorted by CR then name.

```csharp
public static IReadOnlyList<MonsterRef> Distinct(IEnumerable<MonsterRef> monsters)
```

#### Parameters

`monsters` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterFilter_Environments_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Encounters_MonsterRef__"></a> Environments\(IEnumerable<MonsterRef\>\)

The environments any of the monsters lives in, sorted.

```csharp
public static IReadOnlyList<string> Environments(IEnumerable<MonsterRef> monsters)
```

#### Parameters

`monsters` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterFilter_Label_DndMcpAICsharpFun_Features_Encounters_MonsterRef_"></a> Label\(MonsterRef\)

"Harpy · CR 1 · XP 200 · AC 11 · HP 38"; AC and HP are left out when the stat block has none.

```csharp
public static string Label(MonsterRef m)
```

#### Parameters

`m` [MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterFilter_Types_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Encounters_MonsterRef__"></a> Types\(IEnumerable<MonsterRef\>\)

The creature types present in the monsters (lowercase, sorted): the theme choices.

```csharp
public static IReadOnlyList<string> Types(IEnumerable<MonsterRef> monsters)
```

#### Parameters

`monsters` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

