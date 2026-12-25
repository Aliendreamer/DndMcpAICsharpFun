# <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationFailure"></a> Class CanonicalValidationFailure

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CanonicalValidationFailure : IEquatable<CanonicalValidationFailure>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalValidationFailure](DndMcpAICsharpFun.Features.Admin.CanonicalValidationFailure.md)

#### Implements

[IEquatable<CanonicalValidationFailure\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationFailure__ctor_System_String_System_String_System_String_"></a> CanonicalValidationFailure\(string, string, string\)

```csharp
public CanonicalValidationFailure(string File, string Kind, string Detail)
```

#### Parameters

`File` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Detail` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationFailure_Detail"></a> Detail

```csharp
public string Detail { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationFailure_File"></a> File

```csharp
public string File { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationFailure_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

