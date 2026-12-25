# <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan"></a> Struct CampaignPagePlan

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the campaign page reads again for one live change. A catch-up (no part) reads everything. Sessions is the list of
sessions; Journal is the open session's journal, which shows rows of most parts.

```csharp
public readonly record struct CampaignPagePlan : IEquatable<CampaignPagePlan>
```

#### Implements

[IEquatable<CampaignPagePlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan__ctor_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_"></a> CampaignPagePlan\(bool, bool, bool, bool, bool, bool, bool, bool, bool, bool\)

What the campaign page reads again for one live change. A catch-up (no part) reads everything. Sessions is the list of
sessions; Journal is the open session's journal, which shows rows of most parts.

```csharp
public CampaignPagePlan(bool Access, bool Campaign, bool Members, bool Heroes, bool Notes, bool Bastions, bool History = false, bool Sessions = false, bool Journal = false, bool Attendance = false)
```

#### Parameters

`Access` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Campaign` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Members` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Heroes` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Notes` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Bastions` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`History` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Sessions` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Journal` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Attendance` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Access"></a> Access

```csharp
public bool Access { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Attendance"></a> Attendance

```csharp
public bool Attendance { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Bastions"></a> Bastions

```csharp
public bool Bastions { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Campaign"></a> Campaign

```csharp
public bool Campaign { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Heroes"></a> Heroes

```csharp
public bool Heroes { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_History"></a> History

```csharp
public bool History { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Journal"></a> Journal

```csharp
public bool Journal { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Members"></a> Members

```csharp
public bool Members { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Notes"></a> Notes

```csharp
public bool Notes { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_Sessions"></a> Sessions

```csharp
public bool Sessions { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CampaignPagePlan_For_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_"></a> For\(LiveChange\)

```csharp
public static CampaignPagePlan For(LiveChange change)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Returns

 [CampaignPagePlan](DndMcpAICsharpFun.CompanionUI.Live.CampaignPagePlan.md)

