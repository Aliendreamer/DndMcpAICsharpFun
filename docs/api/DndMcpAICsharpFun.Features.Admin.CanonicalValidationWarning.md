# <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationWarning"></a> Class CanonicalValidationWarning

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CanonicalValidationWarning : IEquatable<CanonicalValidationWarning>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalValidationWarning](DndMcpAICsharpFun.Features.Admin.CanonicalValidationWarning.md)

#### Implements

[IEquatable<CanonicalValidationWarning\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationWarning__ctor_System_String_System_String_System_String_System_String_"></a> CanonicalValidationWarning\(string, string, string, string\)

```csharp
public CanonicalValidationWarning(string File, string SourceEntityId, string FieldPath, string MissingTargetId)
```

#### Parameters

`File` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceEntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FieldPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`MissingTargetId` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationWarning_FieldPath"></a> FieldPath

```csharp
public string FieldPath { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationWarning_File"></a> File

```csharp
public string File { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationWarning_MissingTargetId"></a> MissingTargetId

```csharp
public string MissingTargetId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationWarning_SourceEntityId"></a> SourceEntityId

```csharp
public string SourceEntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

