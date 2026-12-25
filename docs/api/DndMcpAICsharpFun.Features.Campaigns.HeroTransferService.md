# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroTransferService"></a> Class HeroTransferService

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Exports a hero the caller owns to a file, and imports a file as the caller's practice hero.
Nothing in a file picks the owner, an id or a campaign. Never logs file contents or sheets.

```csharp
public sealed class HeroTransferService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroTransferService](DndMcpAICsharpFun.Features.Campaigns.HeroTransferService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroTransferService__ctor_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_"></a> HeroTransferService\(HeroRepository\)

Exports a hero the caller owns to a file, and imports a file as the caller's practice hero.
Nothing in a file picks the owner, an id or a campaign. Never logs file contents or sheets.

```csharp
public HeroTransferService(HeroRepository heroes)
```

#### Parameters

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroTransferService_FallbackFileStem"></a> FallbackFileStem

```csharp
public const string FallbackFileStem = "hero"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroTransferService_FileSuffix"></a> FileSuffix

```csharp
public const string FileSuffix = ".hero.json"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroTransferService_ImportedLabel"></a> ImportedLabel

```csharp
public const string ImportedLabel = "Imported"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroTransferService_ExportAsync_System_Int64_System_Int64_"></a> ExportAsync\(long, long\)

```csharp
public Task<HeroExport?> ExportAsync(long userId, long heroId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroExport](DndMcpAICsharpFun.Features.Campaigns.HeroExport.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroTransferService_ImportAsync_System_Int64_System_String_"></a> ImportAsync\(long, string\)

```csharp
public Task<HeroImportResult> ImportAsync(long userId, string json)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`json` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroImportResult](DndMcpAICsharpFun.Features.Campaigns.HeroImportResult.md)\>

