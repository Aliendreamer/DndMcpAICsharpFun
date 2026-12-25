# <a id="DndMcpAICsharpFun_CompanionUI_Components_ViewAwareComponent"></a> Class ViewAwareComponent

Namespace: [DndMcpAICsharpFun.CompanionUI.Components](DndMcpAICsharpFun.CompanionUI.Components.md)  
Assembly: DndMcpAICsharpFun.dll  

A page whose own event handlers may be refused while an admin is viewing: a look-only refusal sets
`LookOnlyMessage` (shown by `LookOnlyBar`) instead of ending the circuit. Every other
exception is rethrown. It re-renders around an event the same way `ComponentBase` does.

```csharp
public abstract class ViewAwareComponent : ComponentBase, IComponent, IHandleAfterRender, IHandleEvent
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComponentBase](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase) ← 
[ViewAwareComponent](DndMcpAICsharpFun.CompanionUI.Components.ViewAwareComponent.md)

#### Derived

[BastionDetail](DndMcpAICsharpFun.CompanionUI.Pages.Bastions.BastionDetail.md), 
[Bastions](DndMcpAICsharpFun.CompanionUI.Pages.Bastions.Bastions.md), 
[Builds](DndMcpAICsharpFun.CompanionUI.Pages.Builds.md), 
[CampaignDetail](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignDetail.md), 
[CampaignLog](DndMcpAICsharpFun.CompanionUI.Components.CampaignLog.md), 
[CampaignTable](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignTable.md), 
[Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.Campaigns.md), 
[Chat](DndMcpAICsharpFun.CompanionUI.Pages.Chat.md), 
[HeroCreate](DndMcpAICsharpFun.CompanionUI.Pages.HeroCreate.md), 
[HeroDetail](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroDetail.md), 
[Heroes](DndMcpAICsharpFun.CompanionUI.Pages.Heroes.md), 
[MapLibrary](DndMcpAICsharpFun.CompanionUI.Pages.MapLibrary.md), 
[MapsTab](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.MapsTab.md), 
[McpAccess](DndMcpAICsharpFun.CompanionUI.Pages.McpAccess.md), 
[Scratch](DndMcpAICsharpFun.CompanionUI.Pages.Scratch.md)

#### Implements

[IComponent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.icomponent), 
[IHandleAfterRender](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleafterrender), 
[IHandleEvent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleevent)

#### Inherited Members

[ComponentBase.OnInitialized\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.oninitialized), 
[ComponentBase.OnInitializedAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.oninitializedasync), 
[ComponentBase.OnParametersSet\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onparametersset), 
[ComponentBase.OnParametersSetAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onparameterssetasync), 
[ComponentBase.StateHasChanged\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.statehaschanged), 
[ComponentBase.ShouldRender\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.shouldrender), 
[ComponentBase.OnAfterRender\(bool\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onafterrender), 
[ComponentBase.OnAfterRenderAsync\(bool\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onafterrenderasync), 
[ComponentBase.InvokeAsync\(Action\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.invokeasync\#microsoft\-aspnetcore\-components\-componentbase\-invokeasync\(system\-action\)), 
[ComponentBase.InvokeAsync\(Func<Task\>\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.invokeasync\#microsoft\-aspnetcore\-components\-componentbase\-invokeasync\(system\-func\(\(system\-threading\-tasks\-task\)\)\)), 
[ComponentBase.DispatchExceptionAsync\(Exception\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.dispatchexceptionasync), 
[ComponentBase.SetParametersAsync\(ParameterView\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.setparametersasync), 
[ComponentBase.RendererInfo](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.rendererinfo), 
[ComponentBase.Assets](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.assets), 
[ComponentBase.AssignedRenderMode](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.assignedrendermode), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Components_ViewAwareComponent_LookOnlyMessage"></a> LookOnlyMessage

The look-only line after a refused change, or null.

```csharp
protected string? LookOnlyMessage { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

