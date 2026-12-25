# <a id="DndMcpAICsharpFun_Features_Maps_MapOptions"></a> Class MapOptions

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

Everything maps need from appsettings: where their pictures are kept (empty: maps are not available) and the image
server that draws them (empty: the page offers uploading only).

```csharp
public sealed class MapOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapOptions](DndMcpAICsharpFun.Features.Maps.MapOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_MaxTimeoutSeconds"></a> MaxTimeoutSeconds

```csharp
public const int MaxTimeoutSeconds = 180
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_Section"></a> Section

```csharp
public const string Section = "MapGeneration"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_AccessKey"></a> AccessKey

```csharp
public string AccessKey { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_BaseUrl"></a> BaseUrl

The ComfyUI server, e.g. <code>http://comfyui:8188</code>.

```csharp
public string BaseUrl { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_Bucket"></a> Bucket

```csharp
public string Bucket { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_ImageServer"></a> ImageServer

The image server's address with a trailing slash, or null when none that can be used is set.

```csharp
public Uri? ImageServer { get; }
```

#### Property Value

 [Uri](https://learn.microsoft.com/dotnet/api/system.uri)?

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_Limit"></a> Limit

```csharp
public TimeSpan Limit { get; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_SecretKey"></a> SecretKey

```csharp
public string SecretKey { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_ServiceUrl"></a> ServiceUrl

The S3-compatible picture store, e.g. <code>http://seaweedfs:8333</code>.

```csharp
public string ServiceUrl { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapOptions_TimeoutSeconds"></a> TimeoutSeconds

The limit of a whole drawing; the chat waits that long at most.

```csharp
public int TimeoutSeconds { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

