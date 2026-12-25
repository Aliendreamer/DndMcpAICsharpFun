# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageStep_GoTo"></a> Class HeroPageStep.GoTo

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroPageStep.GoTo : HeroPageStep, IEquatable<HeroPageStep>, IEquatable<HeroPageStep.GoTo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md) ← 
[HeroPageStep.GoTo](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.GoTo.md)

#### Implements

[IEquatable<HeroPageStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroPageStep.GoTo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageStep_GoTo__ctor_System_String_System_Boolean_System_Boolean_"></a> GoTo\(string, bool, bool\)

```csharp
public GoTo(string Address, bool ForceLoad = false, bool Replace = false)
```

#### Parameters

`Address` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ForceLoad` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Replace` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageStep_GoTo_Address"></a> Address

```csharp
public string Address { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageStep_GoTo_ForceLoad"></a> ForceLoad

```csharp
public bool ForceLoad { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageStep_GoTo_Replace"></a> Replace

```csharp
public bool Replace { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

