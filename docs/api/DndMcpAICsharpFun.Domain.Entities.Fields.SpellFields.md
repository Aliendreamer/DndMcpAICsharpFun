# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields"></a> Class SpellFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellFields : IEquatable<SpellFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellFields](DndMcpAICsharpFun.Domain.Entities.Fields.SpellFields.md)

#### Implements

[IEquatable<SpellFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields__ctor_System_Int32_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_SpellTime__DndMcpAICsharpFun_Domain_Entities_Fields_SpellRange_DndMcpAICsharpFun_Domain_Entities_Fields_SpellComponents_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_SpellDurationItem__System_Boolean_System_Boolean_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> SpellFields\(int, string, IReadOnlyList<SpellTime\>?, SpellRange?, SpellComponents?, IReadOnlyList<SpellDurationItem\>?, bool, bool, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<string\>?, IReadOnlyList<string\>?, IReadOnlyList<string\>?, IReadOnlyList<string\>?\)

```csharp
public SpellFields(int Level, string School, IReadOnlyList<SpellTime>? Time, SpellRange? Range, SpellComponents? Components, IReadOnlyList<SpellDurationItem>? Duration, bool Ritual, bool Concentration, IReadOnlyList<JsonElement>? Entries, IReadOnlyList<JsonElement>? EntriesHigherLevel, IReadOnlyList<string>? DamageInflict, IReadOnlyList<string>? SavingThrow, IReadOnlyList<string>? Classes, IReadOnlyList<string>? ConditionInflict)
```

#### Parameters

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`School` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Time` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellTime](DndMcpAICsharpFun.Domain.Entities.Fields.SpellTime.md)\>?

`Range` [SpellRange](DndMcpAICsharpFun.Domain.Entities.Fields.SpellRange.md)?

`Components` [SpellComponents](DndMcpAICsharpFun.Domain.Entities.Fields.SpellComponents.md)?

`Duration` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellDurationItem](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDurationItem.md)\>?

`Ritual` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Concentration` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`EntriesHigherLevel` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`DamageInflict` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`SavingThrow` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Classes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`ConditionInflict` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Classes"></a> Classes

```csharp
public IReadOnlyList<string>? Classes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Components"></a> Components

```csharp
public SpellComponents? Components { get; init; }
```

#### Property Value

 [SpellComponents](DndMcpAICsharpFun.Domain.Entities.Fields.SpellComponents.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Concentration"></a> Concentration

```csharp
public bool Concentration { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_ConditionInflict"></a> ConditionInflict

```csharp
public IReadOnlyList<string>? ConditionInflict { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_DamageInflict"></a> DamageInflict

```csharp
public IReadOnlyList<string>? DamageInflict { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Duration"></a> Duration

```csharp
public IReadOnlyList<SpellDurationItem>? Duration { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellDurationItem](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDurationItem.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Entries"></a> Entries

```csharp
public IReadOnlyList<JsonElement>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_EntriesHigherLevel"></a> EntriesHigherLevel

```csharp
public IReadOnlyList<JsonElement>? EntriesHigherLevel { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Range"></a> Range

```csharp
public SpellRange? Range { get; init; }
```

#### Property Value

 [SpellRange](DndMcpAICsharpFun.Domain.Entities.Fields.SpellRange.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Ritual"></a> Ritual

```csharp
public bool Ritual { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_SavingThrow"></a> SavingThrow

```csharp
public IReadOnlyList<string>? SavingThrow { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_School"></a> School

```csharp
public string School { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellFields_Time"></a> Time

```csharp
public IReadOnlyList<SpellTime>? Time { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellTime](DndMcpAICsharpFun.Domain.Entities.Fields.SpellTime.md)\>?

