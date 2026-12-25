# <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationResult_Success"></a> Class BookRegistrationResult.Success

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BookRegistrationResult.Success : BookRegistrationResult, IEquatable<BookRegistrationResult>, IEquatable<BookRegistrationResult.Success>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookRegistrationResult](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.md) ← 
[BookRegistrationResult.Success](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.Success.md)

#### Implements

[IEquatable<BookRegistrationResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<BookRegistrationResult.Success\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationResult_Success__ctor_DndMcpAICsharpFun_Domain_IngestionRecord_System_Collections_Generic_IReadOnlyList_System_String__"></a> Success\(IngestionRecord, IReadOnlyList<string\>\)

```csharp
public Success(IngestionRecord Record, IReadOnlyList<string> Suggestions)
```

#### Parameters

`Record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`Suggestions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationResult_Success_Record"></a> Record

```csharp
public IngestionRecord Record { get; init; }
```

#### Property Value

 [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationResult_Success_Suggestions"></a> Suggestions

```csharp
public IReadOnlyList<string> Suggestions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

