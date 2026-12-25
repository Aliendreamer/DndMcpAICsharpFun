# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow"></a> Class BookRow

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

One line of the Books tab: the book, its counts, its live job and its last outcome.

```csharp
public sealed record BookRow : IEquatable<BookRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookRow](DndMcpAICsharpFun.Features.Admin.Books.BookRow.md)

#### Implements

[IEquatable<BookRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow__ctor_System_Int32_System_String_System_String_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__DndMcpAICsharpFun_Domain_IngestionStatus_System_Boolean_System_Boolean_System_Nullable_DndMcpAICsharpFun_Domain_BookAction__System_Nullable_System_DateTime__System_Nullable_System_Boolean__System_String_DndMcpAICsharpFun_Features_Admin_Books_BookJobState_"></a> BookRow\(int, string, string, string?, int?, int?, IngestionStatus, bool, bool, BookAction?, DateTime?, bool?, string?, BookJobState?\)

One line of the Books tab: the book, its counts, its live job and its last outcome.

```csharp
public BookRow(int Id, string DisplayName, string Slug, string? SourceKey, int? Pages, int? Entities, IngestionStatus Status, bool HasFile, bool CanExtract, BookAction? LastAction, DateTime? LastActionAt, bool? LastActionOk, string? LastActionMessage, BookJobState? Running)
```

#### Parameters

`Id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DisplayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Pages` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Entities` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Status` [IngestionStatus](DndMcpAICsharpFun.Domain.IngestionStatus.md)

`HasFile` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`CanExtract` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`LastAction` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)?

`LastActionAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

`LastActionOk` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`LastActionMessage` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Running` [BookJobState](DndMcpAICsharpFun.Features.Admin.Books.BookJobState.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_CanExtract"></a> CanExtract

```csharp
public bool CanExtract { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_DisplayName"></a> DisplayName

```csharp
public string DisplayName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_Entities"></a> Entities

```csharp
public int? Entities { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_HasFile"></a> HasFile

```csharp
public bool HasFile { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_Id"></a> Id

```csharp
public int Id { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_LastAction"></a> LastAction

```csharp
public BookAction? LastAction { get; init; }
```

#### Property Value

 [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_LastActionAt"></a> LastActionAt

```csharp
public DateTime? LastActionAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_LastActionMessage"></a> LastActionMessage

```csharp
public string? LastActionMessage { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_LastActionOk"></a> LastActionOk

```csharp
public bool? LastActionOk { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_Pages"></a> Pages

```csharp
public int? Pages { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_Running"></a> Running

```csharp
public BookJobState? Running { get; init; }
```

#### Property Value

 [BookJobState](DndMcpAICsharpFun.Features.Admin.Books.BookJobState.md)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_Slug"></a> Slug

```csharp
public string Slug { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_SourceKey"></a> SourceKey

```csharp
public string? SourceKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRow_Status"></a> Status

```csharp
public IngestionStatus Status { get; init; }
```

#### Property Value

 [IngestionStatus](DndMcpAICsharpFun.Domain.IngestionStatus.md)

