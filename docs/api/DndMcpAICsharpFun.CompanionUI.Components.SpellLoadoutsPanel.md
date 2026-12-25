# <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel"></a> Class SpellLoadoutsPanel

Namespace: [DndMcpAICsharpFun.CompanionUI.Components](DndMcpAICsharpFun.CompanionUI.Components.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public class SpellLoadoutsPanel : ComponentBase, IComponent, IHandleEvent, IHandleAfterRender, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComponentBase](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase) ← 
[SpellLoadoutsPanel](DndMcpAICsharpFun.CompanionUI.Components.SpellLoadoutsPanel.md)

#### Implements

[IComponent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.icomponent), 
[IHandleEvent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleevent), 
[IHandleAfterRender](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleafterrender), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_CanWrite"></a> CanWrite

The viewer is the hero's owner and the campaign is live; only hides the controls, the database decides.

```csharp
[Parameter]
public bool CanWrite { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_HeroId"></a> HeroId

```csharp
[Parameter]
[EditorRequired]
public long HeroId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_Known"></a> Known

The hero's known spells (the latest sheet): what a loadout may hold and what is struck through when gone.

```csharp
[Parameter]
public IReadOnlyList<string> Known { get; set; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_OnActiveChanged"></a> OnActiveChanged

The active loadout's spells (empty when none), after every read.

```csharp
[Parameter]
public EventCallback<IReadOnlyList<string>> OnActiveChanged { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_OnLookOnly"></a> OnLookOnly

A change was refused while an admin is only looking: the page shows its Look only bar.

```csharp
[Parameter]
public EventCallback OnLookOnly { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_OnInitialized"></a> OnInitialized\(\)

Method invoked when the component is ready to start, having received its
initial parameters from its parent in the render tree.

```csharp
protected override void OnInitialized()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_OnParametersSetAsync"></a> OnParametersSetAsync\(\)

Method invoked when the component has received parameters from its parent in
the render tree, and the incoming values have been assigned to properties.

```csharp
protected override Task OnParametersSetAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing any asynchronous operation.

### <a id="DndMcpAICsharpFun_CompanionUI_Components_SpellLoadoutsPanel_ReloadFromLiveAsync"></a> ReloadFromLiveAsync\(\)

A live change: read the loadouts again as this page's user. Called only from the page's callback. An open editor is kept.

```csharp
public Task ReloadFromLiveAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

