# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_AdminBooks"></a> Class AdminBooks

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Admin](DndMcpAICsharpFun.CompanionUI.Pages.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[Authorize(Policy = "Admin")]
[Route("/admin/library")]
public class AdminBooks : ComponentBase, IComponent, IHandleEvent, IHandleAfterRender, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComponentBase](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase) ← 
[AdminBooks](DndMcpAICsharpFun.CompanionUI.Pages.Admin.AdminBooks.md)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_AdminBooks_EditionParam"></a> EditionParam

```csharp
[SupplyParameterFromQuery(Name = "edition")]
public string? EditionParam { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_AdminBooks_PageParam"></a> PageParam

```csharp
[SupplyParameterFromQuery(Name = "page")]
public int PageParam { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_AdminBooks_SearchParam"></a> SearchParam

```csharp
[SupplyParameterFromQuery(Name = "q")]
public string? SearchParam { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_AdminBooks_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_AdminBooks_OnInitialized"></a> OnInitialized\(\)

Method invoked when the component is ready to start, having received its
initial parameters from its parent in the render tree.

```csharp
protected override void OnInitialized()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_AdminBooks_OnParametersSetAsync"></a> OnParametersSetAsync\(\)

Method invoked when the component has received parameters from its parent in
the render tree, and the incoming values have been assigned to properties.

```csharp
protected override Task OnParametersSetAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing any asynchronous operation.

