# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions"></a> Class ShortRestOptions

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

What the player decides at the end of a short rest. `Slots` is, per key of a recovery counter,
slot level to number; `Points` the keys of the counters that give points to another.

```csharp
public sealed record ShortRestOptions : IEquatable<ShortRestOptions>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ShortRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.ShortRestOptions.md)

#### Implements

[IEquatable<ShortRestOptions\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32___System_Collections_Generic_IReadOnlyList_System_String__System_Boolean_"></a> ShortRestOptions\(IReadOnlyDictionary<string, IReadOnlyDictionary<int, int\>\>?, IReadOnlyList<string\>?, bool\)

What the player decides at the end of a short rest. `Slots` is, per key of a recovery counter,
slot level to number; `Points` the keys of the counters that give points to another.

```csharp
public ShortRestOptions(IReadOnlyDictionary<string, IReadOnlyDictionary<int, int>>? Slots = null, IReadOnlyList<string>? Points = null, bool ExtraDie = false)
```

#### Parameters

`Slots` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>?

`Points` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`ExtraDie` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions_ExtraDie"></a> ExtraDie

```csharp
public bool ExtraDie { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions_Points"></a> Points

```csharp
public IReadOnlyList<string>? Points { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions_Slots"></a> Slots

```csharp
public IReadOnlyDictionary<string, IReadOnlyDictionary<int, int>>? Slots { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>?

