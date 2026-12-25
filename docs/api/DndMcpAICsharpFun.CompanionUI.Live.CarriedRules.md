# <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules"></a> Class CarriedRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the pages make of a typed quantity and weight, and the words about the carried weight.

```csharp
public static class CarriedRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CarriedRules](DndMcpAICsharpFun.CompanionUI.Live.CarriedRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_AnimalText"></a> AnimalText

```csharp
public const string AnimalText = "Aspect of the Beast: write the animal in the feature's description. A bear doubles the limit."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_NotCarriedText"></a> NotCarriedText

```csharp
public const string NotCarriedText = "not carried"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_QuantityText"></a> QuantityText

```csharp
public const string QuantityText = "Quantity: a whole number from 1 to 9999."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_UnknownWeightText"></a> UnknownWeightText

```csharp
public const string UnknownWeightText = "weight unknown"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_WeightText"></a> WeightText

```csharp
public const string WeightText = "Weight: a number from 0 to 100000 pounds, or empty for the book's."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_BandName_DndMcpAICsharpFun_Features_Campaigns_State_LoadBand_"></a> BandName\(LoadBand\)

The short name of what the weight does, beside the speed; null while it does nothing.

```csharp
public static string? BandName(LoadBand band)
```

#### Parameters

`band` [LoadBand](DndMcpAICsharpFun.Features.Campaigns.State.LoadBand.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_Pounds_System_Decimal_"></a> Pounds\(decimal\)

```csharp
public static string Pounds(decimal pounds)
```

#### Parameters

`pounds` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_Reason_DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_"></a> Reason\(CarriedLoad\)

```csharp
public static string? Reason(CarriedLoad load)
```

#### Parameters

`load` [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_Total_DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_"></a> Total\(CarriedLoad\)

```csharp
public static string Total(CarriedLoad load)
```

#### Parameters

`load` [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_TypedQuantity_System_String_System_Int32_"></a> TypedQuantity\(string?, int\)

A number out of range is moved into it, unreadable text changes nothing; both are said.

```csharp
public static (int Quantity, string? Message) TypedQuantity(string? typed, int current)
```

#### Parameters

`typed` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`current` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 \([int](https://learn.microsoft.com/dotnet/api/system.int32) [Quantity](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.string\-.quantity), [string](https://learn.microsoft.com/dotnet/api/system.string)? [Message](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.string\-.message)\)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_TypedWeight_System_String_System_Nullable_System_Decimal__"></a> TypedWeight\(string?, decimal?\)

Empty clears the typed weight; a weight that can't be is refused.

```csharp
public static (decimal? Weight, string? Message) TypedWeight(string? typed, decimal? current)
```

#### Parameters

`typed` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`current` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

#### Returns

 \([decimal](https://learn.microsoft.com/dotnet/api/system.decimal)? [Weight](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.nullable\-system.decimal\-,system.string\-.weight), [string](https://learn.microsoft.com/dotnet/api/system.string)? [Message](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.nullable\-system.decimal\-,system.string\-.message)\)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CarriedRules_Unknown_DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_"></a> Unknown\(CarriedLoad\)

```csharp
public static string? Unknown(CarriedLoad load)
```

#### Parameters

`load` [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

