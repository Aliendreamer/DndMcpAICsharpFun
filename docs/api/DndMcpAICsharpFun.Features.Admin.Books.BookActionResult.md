# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookActionResult"></a> Class BookActionResult

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

The outcome of an admin action as the UI shows it: a flag and a one-line message.

```csharp
public sealed record BookActionResult : IEquatable<BookActionResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookActionResult](DndMcpAICsharpFun.Features.Admin.Books.BookActionResult.md)

#### Implements

[IEquatable<BookActionResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookActionResult__ctor_System_Boolean_System_String_"></a> BookActionResult\(bool, string\)

The outcome of an admin action as the UI shows it: a flag and a one-line message.

```csharp
public BookActionResult(bool Ok, string Message)
```

#### Parameters

`Ok` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Message` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookActionResult_Message"></a> Message

```csharp
public string Message { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookActionResult_Ok"></a> Ok

```csharp
public bool Ok { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

