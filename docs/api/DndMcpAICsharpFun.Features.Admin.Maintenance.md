# <a id="DndMcpAICsharpFun_Features_Admin_Maintenance"></a> Namespace DndMcpAICsharpFun.Features.Admin.Maintenance

### Classes

 [MaintenanceGate](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceGate.md)

Singleton: only one maintenance action runs at a time across all admins; remembers the last outcome.

 [MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)

Outcome of one maintenance action. `IsBusy` means another action held the gate and nothing ran;
`Notice` marks a successful run with findings worth a look (shown as a warning, not an error).

 [MaintenanceService](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceService.md)

Runs the whole-index one-off actions behind the same services the <code>/admin</code> routes use. Each action runs
in its own DI scope so a circuit teardown cannot dispose the services mid-run.

### Enums

 [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)

