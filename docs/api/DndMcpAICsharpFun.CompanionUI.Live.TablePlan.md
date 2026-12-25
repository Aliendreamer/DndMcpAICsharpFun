# <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan"></a> Struct TablePlan

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the Game table reads again for one live change.

```csharp
public readonly record struct TablePlan : IEquatable<TablePlan>
```

#### Implements

[IEquatable<TablePlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan__ctor_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_"></a> TablePlan\(bool, bool, bool, bool, bool, bool, bool, bool, bool, bool\)

What the Game table reads again for one live change.

```csharp
public TablePlan(bool Access, bool Campaign, bool Log, bool Tracker, bool Rolls = false, bool Encounters = false, bool Map = false, bool Session = false, bool Hero = false, bool Attendance = false)
```

#### Parameters

`Access` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Campaign` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Log` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Tracker` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Rolls` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Encounters` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Map` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Session` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Hero` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Attendance` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Access"></a> Access

```csharp
public bool Access { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Attendance"></a> Attendance

```csharp
public bool Attendance { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Campaign"></a> Campaign

```csharp
public bool Campaign { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Encounters"></a> Encounters

```csharp
public bool Encounters { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Hero"></a> Hero

```csharp
public bool Hero { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Log"></a> Log

```csharp
public bool Log { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Map"></a> Map

```csharp
public bool Map { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Rolls"></a> Rolls

```csharp
public bool Rolls { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Session"></a> Session

```csharp
public bool Session { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_Tracker"></a> Tracker

```csharp
public bool Tracker { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TablePlan_For_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_"></a> For\(LiveChange\)

```csharp
public static TablePlan For(LiveChange change)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Returns

 [TablePlan](DndMcpAICsharpFun.CompanionUI.Live.TablePlan.md)

