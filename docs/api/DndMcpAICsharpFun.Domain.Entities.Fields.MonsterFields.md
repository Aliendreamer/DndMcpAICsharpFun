# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields"></a> Class MonsterFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record MonsterFields : IEquatable<MonsterFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterFields](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterFields.md)

#### Implements

[IEquatable<MonsterFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__DndMcpAICsharpFun_Domain_Entities_Fields_MonsterHp_System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__"></a> MonsterFields\(IReadOnlyList<string\>?, JsonElement?, IReadOnlyList<string\>?, IReadOnlyList<JsonElement\>?, MonsterHp?, JsonElement?, int?, int?, int?, int?, int?, int?, JsonElement?, JsonElement?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<string\>?, int?, IReadOnlyList<string\>?, JsonElement?, IReadOnlyList<MonsterBlock\>?, IReadOnlyList<MonsterBlock\>?, IReadOnlyList<MonsterBlock\>?, IReadOnlyList<MonsterBlock\>?, IReadOnlyList<MonsterBlock\>?, IReadOnlyList<string\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<string\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<string\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<string\>?\)

```csharp
public MonsterFields(IReadOnlyList<string>? Size, JsonElement? Type, IReadOnlyList<string>? Alignment, IReadOnlyList<JsonElement>? Ac, MonsterHp? Hp, JsonElement? Speed, int? Str, int? Dex, int? Con, int? Int, int? Wis, int? Cha, JsonElement? Save, JsonElement? Skill, IReadOnlyList<JsonElement>? Resist, IReadOnlyList<JsonElement>? Immune, IReadOnlyList<JsonElement>? Vulnerable, IReadOnlyList<JsonElement>? ConditionImmune, IReadOnlyList<string>? Senses, int? Passive, IReadOnlyList<string>? Languages, JsonElement? Cr, IReadOnlyList<MonsterBlock>? Trait, IReadOnlyList<MonsterBlock>? Action, IReadOnlyList<MonsterBlock>? Bonus, IReadOnlyList<MonsterBlock>? Reaction, IReadOnlyList<MonsterBlock>? Legendary, IReadOnlyList<string>? LegendaryHeader, IReadOnlyList<JsonElement>? Lair, IReadOnlyList<string>? LairHeader, IReadOnlyList<JsonElement>? Spellcasting, IReadOnlyList<string>? Environment, IReadOnlyList<JsonElement>? Variant = null, IReadOnlyList<string>? TraitTags = null)
```

#### Parameters

`Size` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Type` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Alignment` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Ac` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Hp` [MonsterHp](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterHp.md)?

`Speed` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Str` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Dex` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Con` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Int` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Wis` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Cha` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Save` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Skill` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Resist` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Immune` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Vulnerable` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`ConditionImmune` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Senses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Passive` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Languages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Cr` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Trait` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

`Action` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

`Bonus` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

`Reaction` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

`Legendary` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

`LegendaryHeader` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Lair` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`LairHeader` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Spellcasting` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Environment` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Variant` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`TraitTags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Ac"></a> Ac

```csharp
public IReadOnlyList<JsonElement>? Ac { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Action"></a> Action

```csharp
public IReadOnlyList<MonsterBlock>? Action { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Alignment"></a> Alignment

```csharp
public IReadOnlyList<string>? Alignment { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Bonus"></a> Bonus

```csharp
public IReadOnlyList<MonsterBlock>? Bonus { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Cha"></a> Cha

```csharp
public int? Cha { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Con"></a> Con

```csharp
public int? Con { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_ConditionImmune"></a> ConditionImmune

```csharp
public IReadOnlyList<JsonElement>? ConditionImmune { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Cr"></a> Cr

```csharp
public JsonElement? Cr { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Dex"></a> Dex

```csharp
public int? Dex { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Environment"></a> Environment

```csharp
public IReadOnlyList<string>? Environment { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Hp"></a> Hp

```csharp
public MonsterHp? Hp { get; init; }
```

#### Property Value

 [MonsterHp](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterHp.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Immune"></a> Immune

```csharp
public IReadOnlyList<JsonElement>? Immune { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Int"></a> Int

```csharp
public int? Int { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Lair"></a> Lair

```csharp
public IReadOnlyList<JsonElement>? Lair { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_LairHeader"></a> LairHeader

```csharp
public IReadOnlyList<string>? LairHeader { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Languages"></a> Languages

```csharp
public IReadOnlyList<string>? Languages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Legendary"></a> Legendary

```csharp
public IReadOnlyList<MonsterBlock>? Legendary { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_LegendaryHeader"></a> LegendaryHeader

```csharp
public IReadOnlyList<string>? LegendaryHeader { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Passive"></a> Passive

```csharp
public int? Passive { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Reaction"></a> Reaction

```csharp
public IReadOnlyList<MonsterBlock>? Reaction { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Resist"></a> Resist

```csharp
public IReadOnlyList<JsonElement>? Resist { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Save"></a> Save

```csharp
public JsonElement? Save { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Senses"></a> Senses

```csharp
public IReadOnlyList<string>? Senses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Size"></a> Size

```csharp
public IReadOnlyList<string>? Size { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Skill"></a> Skill

```csharp
public JsonElement? Skill { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Speed"></a> Speed

```csharp
public JsonElement? Speed { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Spellcasting"></a> Spellcasting

```csharp
public IReadOnlyList<JsonElement>? Spellcasting { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Str"></a> Str

```csharp
public int? Str { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Trait"></a> Trait

```csharp
public IReadOnlyList<MonsterBlock>? Trait { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_TraitTags"></a> TraitTags

```csharp
public IReadOnlyList<string>? TraitTags { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Type"></a> Type

```csharp
public JsonElement? Type { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Variant"></a> Variant

```csharp
public IReadOnlyList<JsonElement>? Variant { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Vulnerable"></a> Vulnerable

```csharp
public IReadOnlyList<JsonElement>? Vulnerable { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_Wis"></a> Wis

```csharp
public int? Wis { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

