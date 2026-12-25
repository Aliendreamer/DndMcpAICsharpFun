# <a id="DndMcpAICsharpFun_Features_LevelUp_OriginRules"></a> Class OriginRules

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class OriginRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OriginRules](DndMcpAICsharpFun.Features.LevelUp.OriginRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_OriginRules_SpeciesIncreases2014_DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_"></a> SpeciesIncreases2014\(RaceFields\)

Fixed bonuses from a 5etools <code>ability</code> array; "choose" blocks are ignored.

```csharp
public static IReadOnlyDictionary<string, int> SpeciesIncreases2014(RaceFields race)
```

#### Parameters

`race` [RaceFields](DndMcpAICsharpFun.Domain.Entities.Fields.RaceFields.md)

#### Returns

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_OriginRules_ValidateIncreases_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_HeroOrigin_DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_"></a> ValidateIncreases\(DndVersion, HeroOrigin, BackgroundInfo?\)

Null when valid. 2024: +2/+1 or +1/+1/+1 among the abilities the background's corpus entry offers.
2014 custom origin: +2/+1 on different scores. Other 2014 origins are not checked here.

```csharp
public static string? ValidateIncreases(DndVersion edition, HeroOrigin origin, BackgroundInfo? background = null)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`origin` [HeroOrigin](DndMcpAICsharpFun.Domain.HeroOrigin.md)

`background` [BackgroundInfo](DndMcpAICsharpFun.Features.LevelUp.BackgroundInfo.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

