# <a id="DndMcpAICsharpFun_Domain_DerivedValues"></a> Class DerivedValues

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

What the level-up engine itself wrote the last time it rebuilt the sheet: ability totals, maximum hit
points and the lists it owns (feature names only). A player's hand edit is whatever the saved sheet has that this
does not, or lacks that this has. Absent on older saves, which are then assumed to hold no hand edits.

```csharp
public sealed class DerivedValues
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DerivedValues](DndMcpAICsharpFun.Domain.DerivedValues.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Armor"></a> Armor

```csharp
public List<string> Armor { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_ArmorClass"></a> ArmorClass

Armour class, speed and initiative as written (hand adjustment included). Null for a hero the app does not
work them out for, and on older saves: no hand edit is assumed then.

```csharp
public int? ArmorClass { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Breakdowns"></a> Breakdowns

"How it is worked out" texts the replay wrote for the ability scores ("STR".."CHA") and "maxHp".

```csharp
public Dictionary<string, string> Breakdowns { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Cha"></a> Cha

```csharp
public int Cha { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Con"></a> Con

```csharp
public int Con { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Dex"></a> Dex

```csharp
public int Dex { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Features"></a> Features

```csharp
public List<string> Features { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Initiative"></a> Initiative

```csharp
public int? Initiative { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Int"></a> Int

```csharp
public int Int { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_ItemArmorClass"></a> ItemArmorClass

What the attuned or carried magic items add to the armour class (written by the replay).

```csharp
public int ItemArmorClass { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Languages"></a> Languages

```csharp
public List<string> Languages { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_MaxHitPoints"></a> MaxHitPoints

```csharp
public int MaxHitPoints { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Skills"></a> Skills

```csharp
public List<string> Skills { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Speed"></a> Speed

```csharp
public int? Speed { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_SpellAttackBonus"></a> SpellAttackBonus

```csharp
public int? SpellAttackBonus { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_SpellSaveDC"></a> SpellSaveDC

Null on saves made before these were recorded: no spell hand edit is assumed for them.

```csharp
public int? SpellSaveDC { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_SpellSlots"></a> SpellSlots

```csharp
public int[]? SpellSlots { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]?

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Spells"></a> Spells

```csharp
public List<string> Spells { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Str"></a> Str

```csharp
public int Str { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Tools"></a> Tools

```csharp
public List<string> Tools { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_UnarmoredMovement"></a> UnarmoredMovement

What Unarmored Movement adds to the speed without armour and shield (magic items counted), so the editor can
follow a change of armour without the class table.

```csharp
public int UnarmoredMovement { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Weapons"></a> Weapons

```csharp
public List<string> Weapons { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_DerivedValues_Wis"></a> Wis

```csharp
public int Wis { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

