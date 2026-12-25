# <a id="DndMcpAICsharpFun_Infrastructure_Logging_LogMasking"></a> Class LogMasking

Namespace: [DndMcpAICsharpFun.Infrastructure.Logging](DndMcpAICsharpFun.Infrastructure.Logging.md)  
Assembly: DndMcpAICsharpFun.dll  

Serilog-native masking of secrets and personal data on every log event.

```csharp
public static class LogMasking
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LogMasking](DndMcpAICsharpFun.Infrastructure.Logging.LogMasking.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Logging_LogMasking_MaskValue"></a> MaskValue

```csharp
public const string MaskValue = "***MASKED***"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Logging_LogMasking_MaskedPropertyNames"></a> MaskedPropertyNames

```csharp
public static readonly IReadOnlyList<string> MaskedPropertyNames
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Logging_LogMasking_WithDndMasking_Serilog_Configuration_LoggerEnrichmentConfiguration_"></a> WithDndMasking\(LoggerEnrichmentConfiguration\)

```csharp
public static LoggerConfiguration WithDndMasking(this LoggerEnrichmentConfiguration enrich)
```

#### Parameters

`enrich` LoggerEnrichmentConfiguration

#### Returns

 LoggerConfiguration

