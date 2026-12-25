# <a id="DndMcpAICsharpFun_Features_Resolution_ArmorCatalog"></a> Class ArmorCatalog

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Static PHB armor data: name → (base AC, category). Single source of truth for armor base AC — a
character stores only the armor NAME (see `WornArmor`); the resolver looks up
base AC + category here. Same static-data pattern as SavingThrowProficiencies.

```csharp
public static class ArmorCatalog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ArmorCatalog](DndMcpAICsharpFun.Features.Resolution.ArmorCatalog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_ArmorCatalog_Names"></a> Names

```csharp
public static IReadOnlyList<string> Names { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_ArmorCatalog_Lookup_System_String_"></a> Lookup\(string\)

The armour of a name; a "+N" suffix ("Plate +2") is ignored here (see `MagicBonusOf`).

```csharp
public static (int BaseAc, ArmorCategory Category)? Lookup(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 \([int](https://learn.microsoft.com/dotnet/api/system.int32) [BaseAc](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,dndmcpaicsharpfun.features.resolution.armorcategory\-.baseac), [ArmorCategory](DndMcpAICsharpFun.Features.Resolution.ArmorCategory.md) [Category](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,dndmcpaicsharpfun.features.resolution.armorcategory\-.category)\)?

### <a id="DndMcpAICsharpFun_Features_Resolution_ArmorCatalog_MagicBonusOf_System_String_"></a> MagicBonusOf\(string\)

The magic bonus a worn armour name carries ("Plate +2" gives 2); 0 for a plain name or an unknown bonus.

```csharp
public static int MagicBonusOf(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

