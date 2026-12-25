# <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress"></a> Class WizardProgress

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the level-up planner holds that a reload must not replace, and what locks its buttons.

```csharp
public sealed record WizardProgress : IEquatable<WizardProgress>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WizardProgress](DndMcpAICsharpFun.CompanionUI.Live.WizardProgress.md)

#### Implements

[IEquatable<WizardProgress\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_AnswersGiven"></a> AnswersGiven

```csharp
public bool AnswersGiven { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_Busy"></a> Busy

```csharp
public bool Busy { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_ClassChosen"></a> ClassChosen

```csharp
public bool ClassChosen { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_EditedClasses"></a> EditedClasses

```csharp
public int EditedClasses { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_InProgress"></a> InProgress

```csharp
public bool InProgress { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_Loading"></a> Loading

```csharp
public bool Loading { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_Locked"></a> Locked

```csharp
public bool Locked { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_Other"></a> Other

```csharp
public bool Other { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_PlanOpen"></a> PlanOpen

```csharp
public bool PlanOpen { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_Planning"></a> Planning

```csharp
public bool Planning { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_WizardProgress_TargetChanged"></a> TargetChanged

```csharp
public bool TargetChanged { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

