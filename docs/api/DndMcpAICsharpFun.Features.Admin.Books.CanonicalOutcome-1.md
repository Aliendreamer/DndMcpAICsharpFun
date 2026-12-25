# <a id="DndMcpAICsharpFun_Features_Admin_Books_CanonicalOutcome_1"></a> Class CanonicalOutcome<T\>

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

The canonical file of a book and the outcome of an operation on it; <code>Value</code> is null when the file is missing.

```csharp
public sealed record CanonicalOutcome<T> : IEquatable<CanonicalOutcome<T>> where T : struct
```

#### Type Parameters

`T` 

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalOutcome<T\>](DndMcpAICsharpFun.Features.Admin.Books.CanonicalOutcome\-1.md)

#### Implements

[IEquatable<CanonicalOutcome<T\>\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_CanonicalOutcome_1__ctor_System_String_System_Nullable__0__"></a> CanonicalOutcome\(string, T?\)

The canonical file of a book and the outcome of an operation on it; <code>Value</code> is null when the file is missing.

```csharp
public CanonicalOutcome(string Path, T? Value)
```

#### Parameters

`Path` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Value` T?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_CanonicalOutcome_1_Path"></a> Path

```csharp
public string Path { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_CanonicalOutcome_1_Value"></a> Value

```csharp
public T? Value { get; init; }
```

#### Property Value

 T?

