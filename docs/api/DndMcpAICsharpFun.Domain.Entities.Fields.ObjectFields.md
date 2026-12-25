# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields"></a> Class ObjectFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

Structured fields for a D&amp;D `Object` — a non-creature that has combat
statistics (siege weapons, suspended cauldrons, animated doors/statues). A deliberate subset of
`MonsterFields`: objects have Armor Class, Hit Points, immunities, and attack actions,
but none of the creature-only fields (ability scores, CR, senses, legendary/lair actions, etc.).
Uses its OWN `ObjectHp`/`ObjectAttack` sub-types (NOT the shared MonsterHp/
MonsterBlock) so the generated schema inlines them with no <code>$ref</code> — a <code>$ref</code> to a shared
definition dangles when this schema is embedded as a branch in the extraction discriminated union
(Ollama rejects the union with "definitions not in ...").

```csharp
public sealed record ObjectFields : IEquatable<ObjectFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObjectFields](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectFields.md)

#### Implements

[IEquatable<ObjectFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields__ctor_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__DndMcpAICsharpFun_Domain_Entities_Fields_ObjectHp_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_ObjectAttack__System_String_"></a> ObjectFields\(IReadOnlyList<JsonElement\>?, ObjectHp?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<ObjectAttack\>?, string?\)

Structured fields for a D&amp;D `Object` — a non-creature that has combat
statistics (siege weapons, suspended cauldrons, animated doors/statues). A deliberate subset of
`MonsterFields`: objects have Armor Class, Hit Points, immunities, and attack actions,
but none of the creature-only fields (ability scores, CR, senses, legendary/lair actions, etc.).
Uses its OWN `ObjectHp`/`ObjectAttack` sub-types (NOT the shared MonsterHp/
MonsterBlock) so the generated schema inlines them with no <code>$ref</code> — a <code>$ref</code> to a shared
definition dangles when this schema is embedded as a branch in the extraction discriminated union
(Ollama rejects the union with "definitions not in ...").

```csharp
public ObjectFields(IReadOnlyList<JsonElement>? Ac, ObjectHp? Hp, IReadOnlyList<JsonElement>? Immune, IReadOnlyList<JsonElement>? Resist, IReadOnlyList<JsonElement>? Vulnerable, IReadOnlyList<JsonElement>? ConditionImmune, IReadOnlyList<ObjectAttack>? Action, string? Description)
```

#### Parameters

`Ac` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Hp` [ObjectHp](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectHp.md)?

`Immune` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Resist` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Vulnerable` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`ConditionImmune` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Action` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ObjectAttack](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectAttack.md)\>?

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_Ac"></a> Ac

```csharp
public IReadOnlyList<JsonElement>? Ac { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_Action"></a> Action

```csharp
public IReadOnlyList<ObjectAttack>? Action { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ObjectAttack](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectAttack.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_ConditionImmune"></a> ConditionImmune

```csharp
public IReadOnlyList<JsonElement>? ConditionImmune { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_Description"></a> Description

```csharp
public string? Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_Hp"></a> Hp

```csharp
public ObjectHp? Hp { get; init; }
```

#### Property Value

 [ObjectHp](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectHp.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_Immune"></a> Immune

```csharp
public IReadOnlyList<JsonElement>? Immune { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_Resist"></a> Resist

```csharp
public IReadOnlyList<JsonElement>? Resist { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_Vulnerable"></a> Vulnerable

```csharp
public IReadOnlyList<JsonElement>? Vulnerable { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

