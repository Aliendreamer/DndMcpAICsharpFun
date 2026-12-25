# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm"></a> Class OwnCounterForm

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The own counter form as typed. By default a long rest gives all back and a short rest nothing.

```csharp
public sealed class OwnCounterForm
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OwnCounterForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.OwnCounterForm.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_Id"></a> Id

The counter being edited; null for a new one.

```csharp
public string? Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_LongNumber"></a> LongNumber

```csharp
public string LongNumber { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_LongRest"></a> LongRest

```csharp
public BackChoice LongRest { get; set; }
```

#### Property Value

 [BackChoice](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.BackChoice.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_ShortNumber"></a> ShortNumber

```csharp
public string ShortNumber { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_ShortRest"></a> ShortRest

```csharp
public BackChoice ShortRest { get; set; }
```

#### Property Value

 [BackChoice](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.BackChoice.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_Uses"></a> Uses

```csharp
public string Uses { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_ChoiceOf_DndMcpAICsharpFun_Domain_Entities_UsesBack_"></a> ChoiceOf\(UsesBack\)

```csharp
public static BackChoice ChoiceOf(UsesBack back)
```

#### Parameters

`back` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

#### Returns

 [BackChoice](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.BackChoice.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_OwnCounterForm_NumberOf_DndMcpAICsharpFun_Domain_Entities_UsesBack_"></a> NumberOf\(UsesBack\)

```csharp
public static string NumberOf(UsesBack back)
```

#### Parameters

`back` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

