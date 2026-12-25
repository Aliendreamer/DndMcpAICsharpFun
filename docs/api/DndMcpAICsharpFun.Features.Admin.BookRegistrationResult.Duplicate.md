# <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationResult_Duplicate"></a> Class BookRegistrationResult.Duplicate

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

The same file content is already registered; the message names that book.

```csharp
public sealed record BookRegistrationResult.Duplicate : BookRegistrationResult, IEquatable<BookRegistrationResult>, IEquatable<BookRegistrationResult.Duplicate>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookRegistrationResult](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.md) ← 
[BookRegistrationResult.Duplicate](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.Duplicate.md)

#### Implements

[IEquatable<BookRegistrationResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<BookRegistrationResult.Duplicate\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationResult_Duplicate__ctor_System_String_"></a> Duplicate\(string\)

The same file content is already registered; the message names that book.

```csharp
public Duplicate(string Message)
```

#### Parameters

`Message` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationResult_Duplicate_Message"></a> Message

```csharp
public string Message { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

