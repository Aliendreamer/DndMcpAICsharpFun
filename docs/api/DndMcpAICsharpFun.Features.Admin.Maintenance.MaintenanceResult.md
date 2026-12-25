# <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult"></a> Class MaintenanceResult

Namespace: [DndMcpAICsharpFun.Features.Admin.Maintenance](DndMcpAICsharpFun.Features.Admin.Maintenance.md)  
Assembly: DndMcpAICsharpFun.dll  

Outcome of one maintenance action. `IsBusy` means another action held the gate and nothing ran;
`Notice` marks a successful run with findings worth a look (shown as a warning, not an error).

```csharp
public sealed record MaintenanceResult : IEquatable<MaintenanceResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)

#### Implements

[IEquatable<MaintenanceResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult__ctor_System_Boolean_System_String_System_String_System_Boolean_System_Boolean_"></a> MaintenanceResult\(bool, string, string?, bool, bool\)

Outcome of one maintenance action. `IsBusy` means another action held the gate and nothing ran;
`Notice` marks a successful run with findings worth a look (shown as a warning, not an error).

```csharp
public MaintenanceResult(bool Ok, string Summary, string? Detail = null, bool IsBusy = false, bool Notice = false)
```

#### Parameters

`Ok` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Detail` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`IsBusy` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Notice` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult_Detail"></a> Detail

```csharp
public string? Detail { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult_IsBusy"></a> IsBusy

```csharp
public bool IsBusy { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult_Notice"></a> Notice

```csharp
public bool Notice { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult_Ok"></a> Ok

```csharp
public bool Ok { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult_Summary"></a> Summary

```csharp
public string Summary { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult_Busy_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceAction_"></a> Busy\(MaintenanceAction\)

```csharp
public static MaintenanceResult Busy(MaintenanceAction running)
```

#### Parameters

`running` [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)

#### Returns

 [MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)

