# <a id="DndMcpAICsharpFun_Features_Admin_RegisterBookRequest"></a> Class RegisterBookRequest

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[ExcludeFromCodeCoverage]
public sealed record RegisterBookRequest : IEquatable<RegisterBookRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RegisterBookRequest](DndMcpAICsharpFun.Features.Admin.RegisterBookRequest.md)

#### Implements

[IEquatable<RegisterBookRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_RegisterBookRequest__ctor_System_String_System_String_System_String_"></a> RegisterBookRequest\(string, string, string\)

```csharp
public RegisterBookRequest(string SourceName, string Version, string DisplayName)
```

#### Parameters

`SourceName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Version` [string](https://learn.microsoft.com/dotnet/api/system.string)

`DisplayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_RegisterBookRequest_DisplayName"></a> DisplayName

```csharp
public string DisplayName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_RegisterBookRequest_SourceName"></a> SourceName

```csharp
public string SourceName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_RegisterBookRequest_Version"></a> Version

```csharp
public string Version { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

