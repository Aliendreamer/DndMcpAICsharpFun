# <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardItemPicker"></a> Class RewardItemPicker

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The item list opened for one line of a reward, or to add one.

```csharp
public sealed class RewardItemPicker
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardItemPicker](DndMcpAICsharpFun.CompanionUI.Live.RewardItemPicker.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardItemPicker__ctor_DndMcpAICsharpFun_Features_Encounters_Treasure_ITreasureSource_DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_Microsoft_Extensions_Logging_ILogger_"></a> RewardItemPicker\(ITreasureSource, IEquipmentCatalog, ILogger\)

The item list opened for one line of a reward, or to add one.

```csharp
public RewardItemPicker(ITreasureSource treasure, IEquipmentCatalog catalog, ILogger log)
```

#### Parameters

`treasure` [ITreasureSource](DndMcpAICsharpFun.Features.Encounters.Treasure.ITreasureSource.md)

`catalog` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardItemPicker_At"></a> At

The line the pick replaces; null to add one.

```csharp
public int? At { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardItemPicker_Form"></a> Form

```csharp
public HeroGiftForm? Form { get; }
```

#### Property Value

 [HeroGiftForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroGiftForm.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardItemPicker_Replaces"></a> Replaces

The name on that line.

```csharp
public string? Replaces { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardItemPicker_Close"></a> Close\(\)

```csharp
public void Close()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardItemPicker_OpenAsync_System_Nullable_System_Int32__System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> OpenAsync\(int?, string?, DndVersion, CancellationToken\)

Opens the list, on the kind and bonus when the line is an open item ("+1 Weapon").

```csharp
public Task<string?> OpenAsync(int? at, string? line, DndVersion edition, CancellationToken ct)
```

#### Parameters

`at` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`line` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

Why the list couldn't be read; null when it was, or when a newer opening or closing came first.

