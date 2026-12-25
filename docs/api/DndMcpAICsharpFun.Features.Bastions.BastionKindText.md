# <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText"></a> Class BastionKindText

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

The one place that words the Bastion kinds for the pages and messages.

```csharp
public static class BastionKindText
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionKindText](DndMcpAICsharpFun.Features.Bastions.BastionKindText.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_AnyFocusLabel"></a> AnyFocusLabel

```csharp
public const string AnyFocusLabel = "any"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_Label_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_"></a> Label\(FacilitySpace\)

```csharp
public static string Label(this FacilitySpace s)
```

#### Parameters

`s` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_Label_DndMcpAICsharpFun_Features_Bastions_BastionOrder_"></a> Label\(BastionOrder\)

```csharp
public static string Label(this BastionOrder o)
```

#### Parameters

`o` [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_Label_DndMcpAICsharpFun_Features_Bastions_FocusKind_"></a> Label\(FocusKind\)

```csharp
public static string Label(this FocusKind f)
```

#### Parameters

`f` [FocusKind](DndMcpAICsharpFun.Features.Bastions.FocusKind.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_Label_DndMcpAICsharpFun_Features_Bastions_FacilityType_"></a> Label\(FacilityType\)

```csharp
public static string Label(this FacilityType t)
```

#### Parameters

`t` [FacilityType](DndMcpAICsharpFun.Features.Bastions.FacilityType.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_Label_DndMcpAICsharpFun_Features_Bastions_PrerequisiteKind_"></a> Label\(PrerequisiteKind\)

```csharp
public static string Label(this PrerequisiteKind k)
```

#### Parameters

`k` [PrerequisiteKind](DndMcpAICsharpFun.Features.Bastions.PrerequisiteKind.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_ParseKind_System_String_"></a> ParseKind\(string?\)

The prerequisite kind the data's text names; `Other` for anything else.

```csharp
public static PrerequisiteKind ParseKind(string? text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [PrerequisiteKind](DndMcpAICsharpFun.Features.Bastions.PrerequisiteKind.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_TryParse_System_String_DndMcpAICsharpFun_Features_Bastions_FacilitySpace__"></a> TryParse\(string?, out FacilitySpace\)

```csharp
public static bool TryParse(string? text, out FacilitySpace space)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`space` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_TryParse_System_String_DndMcpAICsharpFun_Features_Bastions_BastionOrder__"></a> TryParse\(string?, out BastionOrder\)

```csharp
public static bool TryParse(string? text, out BastionOrder order)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`order` [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionKindText_TryParse_System_String_DndMcpAICsharpFun_Features_Bastions_FocusKind__"></a> TryParse\(string?, out FocusKind\)

```csharp
public static bool TryParse(string? text, out FocusKind focus)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`focus` [FocusKind](DndMcpAICsharpFun.Features.Bastions.FocusKind.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

