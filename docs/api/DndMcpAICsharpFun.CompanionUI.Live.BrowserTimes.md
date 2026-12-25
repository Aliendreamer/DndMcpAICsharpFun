# <a id="DndMcpAICsharpFun_CompanionUI_Live_BrowserTimes"></a> Class BrowserTimes

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Times in the reader's own time zone, which only the browser knows.

```csharp
public static class BrowserTimes
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BrowserTimes](DndMcpAICsharpFun.CompanionUI.Live.BrowserTimes.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_BrowserTimes_Function"></a> Function

```csharp
public const string Function = "localTimes"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_BrowserTimes_ToLocalAsync_Microsoft_JSInterop_IJSRuntime_System_Collections_Generic_IReadOnlyList_System_DateTime__Microsoft_Extensions_Logging_ILogger_"></a> ToLocalAsync\(IJSRuntime, IReadOnlyList<DateTime\>, ILogger\)

The server's zone when the script can't be asked (a prerendered page, a closed browser).

```csharp
public static Task<IReadOnlyList<DateTime>> ToLocalAsync(IJSRuntime js, IReadOnlyList<DateTime> utc, ILogger log)
```

#### Parameters

`js` [IJSRuntime](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop.ijsruntime)

`utc` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)\>

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_BrowserTimes_TodayAsync_Microsoft_JSInterop_IJSRuntime_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_"></a> TodayAsync\(IJSRuntime, TimeProvider, ILogger\)

The browser's own date; the server's when the script can't be asked.

```csharp
public static Task<DateOnly> TodayAsync(IJSRuntime js, TimeProvider time, ILogger log)
```

#### Parameters

`js` [IJSRuntime](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop.ijsruntime)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly)\>

