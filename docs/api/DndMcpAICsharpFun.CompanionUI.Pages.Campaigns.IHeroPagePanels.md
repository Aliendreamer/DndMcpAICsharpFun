# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPagePanels"></a> Interface IHeroPagePanels

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What the model asks of the two panels that keep their own state: the level-up wizard and the spell loadouts.

```csharp
public interface IHeroPagePanels
```

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPagePanels_PlanOpen"></a> PlanOpen

A level plan holds something a reload must not replace.

```csharp
bool PlanOpen { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPagePanels_PlanSaving"></a> PlanSaving

The wizard is planning, loading or saving.

```csharp
bool PlanSaving { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPagePanels_ReloadLoadoutsAsync"></a> ReloadLoadoutsAsync\(\)

```csharp
Task ReloadLoadoutsAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPagePanels_RestartPlanAsync_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> RestartPlanAsync\(CharacterSheet\)

```csharp
Task RestartPlanAsync(CharacterSheet sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

