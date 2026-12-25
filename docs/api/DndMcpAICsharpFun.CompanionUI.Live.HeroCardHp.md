# <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroCardHp"></a> Class HeroCardHp

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The hit points on a hero card: the running fight's while the hero is in one, else the hero's own.

```csharp
public static class HeroCardHp
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroCardHp](DndMcpAICsharpFun.CompanionUI.Live.HeroCardHp.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroCardHp_Conditions_DndMcpAICsharpFun_Domain_Hero_System_Collections_Generic_IReadOnlyDictionary_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightHp__"></a> Conditions\(Hero, IReadOnlyDictionary<long, FightHp\>\)

The conditions on a hero card: the running fight's while the hero is in one, else the hero's own;
none for a dead hero.

```csharp
public static IReadOnlyList<Condition> Conditions(Hero hero, IReadOnlyDictionary<long, FightHp> fight)
```

#### Parameters

`hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`fight` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroCardHp_Text_DndMcpAICsharpFun_Domain_Hero_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyDictionary_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightHp__"></a> Text\(Hero, DndVersion, IReadOnlyDictionary<long, FightHp\>\)

```csharp
public static string Text(Hero hero, DndVersion edition, IReadOnlyDictionary<long, FightHp> fight)
```

#### Parameters

`hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`fight` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

