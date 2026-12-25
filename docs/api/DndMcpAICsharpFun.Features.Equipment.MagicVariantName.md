# <a id="DndMcpAICsharpFun_Features_Equipment_MagicVariantName"></a> Class MagicVariantName

Namespace: [DndMcpAICsharpFun.Features.Equipment](DndMcpAICsharpFun.Features.Equipment.md)  
Assembly: DndMcpAICsharpFun.dll  

The name of a +N armour, shield or weapon: the plain item's name, a space and "+N" ("Plate Armor +2"). The books list
these as one generic magic item per kind ("Armor, +1, +2, or +3") with a <code>variants</code> list; the equipment picker
builds the name from the chosen item and bonus, and the engine reads the bonus back from it.

```csharp
public static class MagicVariantName
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicVariantName](DndMcpAICsharpFun.Features.Equipment.MagicVariantName.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Equipment_MagicVariantName_KnownBonuses"></a> KnownBonuses

The bonuses the engine accepts when it has no item data at hand: the three variants of the generic
"+1, +2, or +3" items of both editions. Anything else ("+4") is not a bonus.

```csharp
public static readonly IReadOnlyList<int> KnownBonuses
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Equipment_MagicVariantName_Compose_System_String_System_Int32_"></a> Compose\(string, int\)

"Plate Armor" and 2 give "Plate Armor +2"; a bonus of 0 or less gives the plain name.

```csharp
public static string Compose(string baseName, int bonus)
```

#### Parameters

`baseName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`bonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Equipment_MagicVariantName_ShieldBonus_System_Collections_Generic_IEnumerable_System_String__"></a> ShieldBonus\(IEnumerable<string\>\)

The best shield bonus among the equipment ("Shield +1" gives 1); 0 when there is no magic shield.

```csharp
public static int ShieldBonus(IEnumerable<string> equipment)
```

#### Parameters

`equipment` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Equipment_MagicVariantName_Split_System_String_System_Collections_Generic_IReadOnlyCollection_System_Int32__"></a> Split\(string?, IReadOnlyCollection<int\>?\)

Splits "Plate Armor +2" into ("Plate Armor", 2). A name without a suffix, or with a bonus not in
<code class="paramref">allowed</code> (default `KnownBonuses`), is returned whole with a bonus of 0.

```csharp
public static (string Base, int Bonus) Split(string? name, IReadOnlyCollection<int>? allowed = null)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`allowed` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

#### Returns

 \([string](https://learn.microsoft.com/dotnet/api/system.string) [Base](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.base), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Bonus](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.bonus)\)

