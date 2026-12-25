# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesStore"></a> Class OverridesStore

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads/writes <code>books/canonical/&lt;slug&gt;.overrides.json</code>.

```csharp
public sealed class OverridesStore
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OverridesStore](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesStore.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesStore__ctor_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__"></a> OverridesStore\(IOptions<EntityIngestionOptions\>\)

Reads/writes <code>books/canonical/&lt;slug&gt;.overrides.json</code>.

```csharp
public OverridesStore(IOptions<EntityIngestionOptions> options)
```

#### Parameters

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesStore_LoadAsync_System_String_System_Threading_CancellationToken_"></a> LoadAsync\(string, CancellationToken\)

```csharp
public Task<EntityOverrides> LoadAsync(string bookSlug, CancellationToken ct)
```

#### Parameters

`bookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesStore_SaveAsync_System_String_DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_System_Threading_CancellationToken_"></a> SaveAsync\(string, EntityOverrides, CancellationToken\)

```csharp
public Task SaveAsync(string bookSlug, EntityOverrides overrides, CancellationToken ct)
```

#### Parameters

`bookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`overrides` [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

