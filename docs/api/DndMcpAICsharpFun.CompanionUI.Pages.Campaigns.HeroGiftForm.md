# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm"></a> Class HeroGiftForm

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The "Give magic item" form: the list narrowed by name and rarity, and the item picked.

```csharp
public sealed class HeroGiftForm
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroGiftForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroGiftForm.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_GiftRead_"></a> HeroGiftForm\(GiftRead\)

The "Give magic item" form: the list narrowed by name and rarity, and the item picked.

```csharp
public HeroGiftForm(GiftRead read)
```

#### Parameters

`read` [GiftRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.GiftRead.md)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_FailedText"></a> FailedText

```csharp
public const string FailedText = "The item couldn't be given. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_GuideNote"></a> GuideNote

```csharp
public const string GuideNote = "This is only a guide: give what fits your story."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_ListFailedText"></a> ListFailedText

```csharp
public const string ListFailedText = "The magic items couldn't be read. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_NoneText"></a> NoneText

```csharp
public const string NoneText = "The books on file have no magic items for this edition."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_NotLoadedText"></a> NotLoadedText

```csharp
public const string NotLoadedText = "The item list is not loaded."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_OpenText"></a> OpenText

```csharp
public const string OpenText = "Give magic item"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_RevealFailedText"></a> RevealFailedText

```csharp
public const string RevealFailedText = "The item couldn't be revealed. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_RevealText"></a> RevealText

```csharp
public const string RevealText = "Reveal"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_SecretNote"></a> SecretNote

```csharp
public const string SecretNote = "Armour class and bonuses still show."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_SecretText"></a> SecretText

```csharp
public const string SecretText = "Only for the DM and this hero"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Any"></a> Any

```csharp
public bool Any { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Guide"></a> Guide

```csharp
public string Guide { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Item"></a> Item

```csharp
public string? Item { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Kind"></a> Kind

Only items whose kind has this word in it, such as "Weapon"; empty for every kind.

```csharp
public string Kind { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Rarities"></a> Rarities

```csharp
public IReadOnlyList<string> Rarities { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Rarity"></a> Rarity

```csharp
public string Rarity { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Search"></a> Search

```csharp
public string Search { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Secret"></a> Secret

```csharp
public bool Secret { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Shown"></a> Shown

```csharp
public IReadOnlyList<GiftItem> Shown { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[GiftItem](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftItem.md)\>

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_DoneText_System_String_System_String_"></a> DoneText\(string, string\)

```csharp
public static string DoneText(string item, string hero)
```

#### Parameters

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`hero` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Pick_System_String_"></a> Pick\(string\)

```csharp
public void Pick(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_Refusal_DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftResult_"></a> Refusal\(GiftResult\)

Why nothing was given; null when it was.

```csharp
public static string? Refusal(GiftResult result)
```

#### Parameters

`result` [GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroGiftForm_RevealRefusal_DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftResult_"></a> RevealRefusal\(GiftResult\)

Why nothing was revealed; null when it was.

```csharp
public static string? RevealRefusal(GiftResult result)
```

#### Parameters

`result` [GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

