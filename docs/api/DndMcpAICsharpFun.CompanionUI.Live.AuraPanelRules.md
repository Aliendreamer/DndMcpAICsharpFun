# <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules"></a> Class AuraPanelRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the Game table's aura switches show and who sees a switch, as pure functions. The database (row-level
security) is the real gate; this only hides switches a user could not use.

```csharp
public static class AuraPanelRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AuraPanelRules](DndMcpAICsharpFun.CompanionUI.Live.AuraPanelRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_AuraOffText"></a> AuraOffText

```csharp
public const string AuraOffText = "Aura: off"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_AuraOnText"></a> AuraOnText

```csharp
public const string AuraOnText = "Aura: on"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_InAuraText"></a> InAuraText

```csharp
public const string InAuraText = "In aura"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_PartyTitle"></a> PartyTitle

```csharp
public const string PartyTitle = "Aura of Protection"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_RefusedText"></a> RefusedText

```csharp
public const string RefusedText = "That change was refused."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_CanSwitch_System_Nullable_DndMcpAICsharpFun_Domain_CampaignRole__System_Int64_System_Int64_"></a> CanSwitch\(CampaignRole?, long, long\)

Owner and Co-DM switch any hero; a Player only their own hero; a Viewer never.

```csharp
public static bool CanSwitch(CampaignRole? role, long heroOwnerId, long userId)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

`heroOwnerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_IsPaladin_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> IsPaladin\(CharacterSheet?\)

A paladin has the aura switch; every other hero has the "In aura" switch. A sheet that cannot be read is no paladin.

```csharp
public static bool IsPaladin(CharacterSheet? sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_AuraPanelRules_PaladinText_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Features_Dice_AuraState_"></a> PaladinText\(CharacterSheet, AuraState\)

"Aura: on (10 ft)" for a paladin whose aura is on, "Aura: off" when off.

```csharp
public static string PaladinText(CharacterSheet sheet, AuraState state)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [AuraState](DndMcpAICsharpFun.Features.Dice.AuraState.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

