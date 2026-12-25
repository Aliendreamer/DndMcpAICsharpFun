# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse"></a> Class CanonicalFeatureUse

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

How often one limited feature can be used, as a book file's <code>featureUses</code> says it. Keys are stored in
heroes' states: never change one.

```csharp
public sealed record CanonicalFeatureUse : IEquatable<CanonicalFeatureUse>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalFeatureUse](DndMcpAICsharpFun.Domain.Entities.CanonicalFeatureUse.md)

#### Implements

[IEquatable<CanonicalFeatureUse\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse__ctor_System_String_System_String_System_String_System_Int32_DndMcpAICsharpFun_Domain_Entities_FeatureUseKind_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Domain_Entities_UseCount_DndMcpAICsharpFun_Domain_Entities_UsesBack_DndMcpAICsharpFun_Domain_Entities_UsesBack_System_String_System_String_System_Nullable_System_Int32__System_String_System_String_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32__System_Boolean_System_Collections_Generic_IReadOnlyList_System_String__"></a> CanonicalFeatureUse\(string, string, string, int, FeatureUseKind, IReadOnlyList<string\>, UseCount?, UsesBack?, UsesBack?, string?, string?, int?, string?, string?, int?, IReadOnlyDictionary<int, int\>?, bool, IReadOnlyList<string\>?\)

How often one limited feature can be used, as a book file's <code>featureUses</code> says it. Keys are stored in
heroes' states: never change one.

```csharp
public CanonicalFeatureUse(string Key, string EntityId, string Feature, int Level, FeatureUseKind Kind, IReadOnlyList<string> Sentences, UseCount? Count = null, UsesBack? ShortRest = null, UsesBack? LongRest = null, string? Changes = null, string? Pool = null, int? RecoversSlotsUpTo = null, string? RecoversHalfLevelOf = null, string? WaitDice = null, int? WaitDays = null, IReadOnlyDictionary<int, int>? Die = null, bool Repeats = false, IReadOnlyList<string>? NotFor = null)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Feature` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Kind` [FeatureUseKind](DndMcpAICsharpFun.Domain.Entities.FeatureUseKind.md)

`Sentences` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Count` [UseCount](DndMcpAICsharpFun.Domain.Entities.UseCount.md)?

`ShortRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)?

`LongRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)?

`Changes` [string](https://learn.microsoft.com/dotnet/api/system.string)?

Kind Change: the key it changes.

`Pool` [string](https://learn.microsoft.com/dotnet/api/system.string)?

Counters of one pool are one counter, the highest maximum counts.

`RecoversSlotsUpTo` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

May be used at the end of a short rest to regain slots up to this level, half the class
level rounded up.

`RecoversHalfLevelOf` [string](https://learn.microsoft.com/dotnet/api/system.string)?

Same moment: gives back half the class level rounded down to this key.

`WaitDice` [string](https://learn.microsoft.com/dotnet/api/system.string)?

"2d4": after a special use it waits that many long rests.

`WaitDays` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

After a special use it waits that many days.

`Die` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

Kind ShortRestDie: level reached to die size.

`Repeats` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

A feat that can be taken more than once: each taking has its own counter.

`NotFor` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

A species: the variants, also of other books, that replace this trait. A feat: the species with a
trait of the same name.

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Changes"></a> Changes

Kind Change: the key it changes.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Changes { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Count"></a> Count

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public UseCount? Count { get; init; }
```

#### Property Value

 [UseCount](DndMcpAICsharpFun.Domain.Entities.UseCount.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Die"></a> Die

Kind ShortRestDie: level reached to die size.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyDictionary<int, int>? Die { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Feature"></a> Feature

```csharp
public string Feature { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Kind"></a> Kind

```csharp
public FeatureUseKind Kind { get; init; }
```

#### Property Value

 [FeatureUseKind](DndMcpAICsharpFun.Domain.Entities.FeatureUseKind.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_LongRest"></a> LongRest

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public UsesBack? LongRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_NotFor"></a> NotFor

A species: the variants, also of other books, that replace this trait. A feat: the species with a
trait of the same name.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<string>? NotFor { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Pool"></a> Pool

Counters of one pool are one counter, the highest maximum counts.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Pool { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_RecoversHalfLevelOf"></a> RecoversHalfLevelOf

Same moment: gives back half the class level rounded down to this key.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? RecoversHalfLevelOf { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_RecoversSlotsUpTo"></a> RecoversSlotsUpTo

May be used at the end of a short rest to regain slots up to this level, half the class
level rounded up.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? RecoversSlotsUpTo { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Repeats"></a> Repeats

A feat that can be taken more than once: each taking has its own counter.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public bool Repeats { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_Sentences"></a> Sentences

```csharp
public IReadOnlyList<string> Sentences { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_ShortRest"></a> ShortRest

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public UsesBack? ShortRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_WaitDays"></a> WaitDays

After a special use it waits that many days.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? WaitDays { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_WaitDice"></a> WaitDice

"2d4": after a special use it waits that many long rests.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? WaitDice { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

