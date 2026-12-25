# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry"></a> Class BookSourceRegistry

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BookSourceRegistry
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookSourceRegistry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookSourceRegistry.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry__ctor_System_String_"></a> BookSourceRegistry\(string\)

```csharp
public BookSourceRegistry(string booksJsonPath = "5etools/books.json")
```

#### Parameters

`booksJsonPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_GetAll"></a> GetAll\(\)

```csharp
public IReadOnlyList<FivetoolsBookInfo> GetAll()
```

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FivetoolsBookInfo](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsBookInfo.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_GetByGroup_System_String_"></a> GetByGroup\(string\)

```csharp
public IReadOnlyList<string> GetByGroup(string group)
```

#### Parameters

`group` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_ResolveIntent_System_String_"></a> ResolveIntent\(string\)

```csharp
public IReadOnlyList<string> ResolveIntent(string intent)
```

#### Parameters

`intent` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_SuggestByName_System_String_System_Int32_"></a> SuggestByName\(string, int\)

```csharp
public IReadOnlyList<string> SuggestByName(string displayName, int top = 3)
```

#### Parameters

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`top` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_TryGetBook_System_String_"></a> TryGetBook\(string\)

```csharp
public FivetoolsBookInfo? TryGetBook(string sourceKey)
```

#### Parameters

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [FivetoolsBookInfo](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsBookInfo.md)?

