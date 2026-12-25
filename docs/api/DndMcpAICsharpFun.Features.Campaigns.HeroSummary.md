# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSummary"></a> Class HeroSummary

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class HeroSummary
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroSummary](DndMcpAICsharpFun.Features.Campaigns.HeroSummary.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSummary_NoClass"></a> NoClass

```csharp
public const string NoClass = "No class yet"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSummary_ClassLine_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> ClassLine\(CharacterSheet?\)

```csharp
public static string ClassLine(CharacterSheet? sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSummary_CurrentHp_DndMcpAICsharpFun_Domain_Hero_DndMcpAICsharpFun_Domain_DndVersion_"></a> CurrentHp\(Hero, DndVersion\)

The current hit points a hero card shows: what the state says, at most that maximum.

```csharp
public static int CurrentHp(Hero hero, DndVersion edition)
```

#### Parameters

`hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSummary_MaxHp_DndMcpAICsharpFun_Domain_Hero_DndMcpAICsharpFun_Domain_DndVersion_"></a> MaxHp\(Hero, DndVersion\)

The hit point maximum a hero card shows: the sheet's, as the hero's exhaustion leaves it.

```csharp
public static int MaxHp(Hero hero, DndVersion edition)
```

#### Parameters

`hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

