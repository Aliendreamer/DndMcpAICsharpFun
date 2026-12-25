# <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate"></a> Class MaintenanceGate

Namespace: [DndMcpAICsharpFun.Features.Admin.Maintenance](DndMcpAICsharpFun.Features.Admin.Maintenance.md)  
Assembly: DndMcpAICsharpFun.dll  

Singleton: only one maintenance action runs at a time across all admins; remembers the last outcome.

```csharp
public sealed class MaintenanceGate
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MaintenanceGate](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceGate.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate__ctor_System_TimeProvider_"></a> MaintenanceGate\(TimeProvider\)

Singleton: only one maintenance action runs at a time across all admins; remembers the last outcome.

```csharp
public MaintenanceGate(TimeProvider time)
```

#### Parameters

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_Current"></a> Current

```csharp
public MaintenanceAction? Current { get; }
```

#### Property Value

 [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)?

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_IsBusy"></a> IsBusy

```csharp
public bool IsBusy { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_LastAction"></a> LastAction

```csharp
public MaintenanceAction? LastAction { get; }
```

#### Property Value

 [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)?

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_LastFinishedAt"></a> LastFinishedAt

```csharp
public DateTimeOffset? LastFinishedAt { get; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_LastResult"></a> LastResult

```csharp
public MaintenanceResult? LastResult { get; }
```

#### Property Value

 [MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_Exit_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceAction_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceResult_"></a> Exit\(MaintenanceAction, MaintenanceResult\)

```csharp
public void Exit(MaintenanceAction action, MaintenanceResult result)
```

#### Parameters

`action` [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)

`result` [MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_TryEnter_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceAction_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceAction__"></a> TryEnter\(MaintenanceAction, out MaintenanceAction\)

```csharp
public bool TryEnter(MaintenanceAction action, out MaintenanceAction running)
```

#### Parameters

`action` [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)

`running` [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_Changed"></a> Changed

```csharp
public event Action? Changed
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action)?

