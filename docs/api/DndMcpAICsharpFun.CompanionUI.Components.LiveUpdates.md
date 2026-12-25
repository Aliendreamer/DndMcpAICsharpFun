# <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates"></a> Class LiveUpdates

Namespace: [DndMcpAICsharpFun.CompanionUI.Components](DndMcpAICsharpFun.CompanionUI.Components.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public class LiveUpdates : ComponentBase, IComponent, IHandleEvent, IHandleAfterRender, IAsyncDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComponentBase](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase) ← 
[LiveUpdates](DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates.md)

#### Implements

[IComponent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.icomponent), 
[IHandleEvent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleevent), 
[IHandleAfterRender](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleafterrender), 
[IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_CampaignId"></a> CampaignId

The campaign to listen to; null listens for invites only.

```csharp
[Parameter]
public long? CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_OnChanged"></a> OnChanged

A part of the campaign changed, or (Part null) everything should be reloaded.

```csharp
[Parameter]
public EventCallback<LiveChange> OnChanged { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback\-1)<[LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_OnInvitesChanged"></a> OnInvitesChanged

```csharp
[Parameter]
public EventCallback OnInvitesChanged { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_DisposeAsync"></a> DisposeAsync\(\)

Performs application-defined tasks associated with freeing, releasing, or
resetting unmanaged resources asynchronously.

```csharp
public ValueTask DisposeAsync()
```

#### Returns

 [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask)

A task that represents the asynchronous dispose operation.

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_InvitesFromScript"></a> InvitesFromScript\(\)

```csharp
[JSInvokable("OnInvitesChanged")]
public Task InvitesFromScript()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_OnAfterRenderAsync_System_Boolean_"></a> OnAfterRenderAsync\(bool\)

Method invoked after each time the component has been rendered interactively and the UI has finished
updating (for example, after elements have been added to the browser DOM). Any `ElementReference`
fields will be populated by the time this runs.

This method is not invoked during prerendering or server-side rendering, because those processes
are not attached to any live browser DOM and are already complete before the DOM is updated.

Note that the component does not automatically re-render after the completion of any returned `Task`,
because that would cause an infinite render loop.

```csharp
protected override Task OnAfterRenderAsync(bool firstRender)
```

#### Parameters

`firstRender` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Set to <code>true</code> if this is the first time `OnAfterRender` has been invoked
on this component instance; otherwise <code>false</code>.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing any asynchronous operation.

#### Remarks

The `OnAfterRender` and `OnAfterRenderAsync` lifecycle methods
are useful for performing interop, or interacting with values received from <code>@ref</code>.
Use the <code class="paramref">firstRender</code> parameter to ensure that initialization work is only performed
once.

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_OnCampaignChanged_System_String_System_Nullable_System_Int64__"></a> OnCampaignChanged\(string?, long?\)

```csharp
[JSInvokable]
public Task OnCampaignChanged(string? part, long? itemId)
```

#### Parameters

`part` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`itemId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_OnCatchUp"></a> OnCatchUp\(\)

```csharp
[JSInvokable]
public Task OnCatchUp()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_LiveUpdates_OnInitialized"></a> OnInitialized\(\)

Method invoked when the component is ready to start, having received its
initial parameters from its parent in the render tree.

```csharp
protected override void OnInitialized()
```

