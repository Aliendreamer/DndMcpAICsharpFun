# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalBookMetadata"></a> Class CanonicalBookMetadata

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CanonicalBookMetadata : IEquatable<CanonicalBookMetadata>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalBookMetadata](DndMcpAICsharpFun.Domain.Entities.CanonicalBookMetadata.md)

#### Implements

[IEquatable<CanonicalBookMetadata\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalBookMetadata__ctor_System_String_System_String_System_String_System_String_"></a> CanonicalBookMetadata\(string, string, string, string\)

```csharp
public CanonicalBookMetadata(string SourceBook, string Edition, string FileHash, string DisplayName)
```

#### Parameters

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`DisplayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalBookMetadata_DisplayName"></a> DisplayName

```csharp
public string DisplayName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalBookMetadata_Edition"></a> Edition

```csharp
public string Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalBookMetadata_FileHash"></a> FileHash

```csharp
public string FileHash { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalBookMetadata_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

