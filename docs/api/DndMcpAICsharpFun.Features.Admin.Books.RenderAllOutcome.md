# <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllOutcome"></a> Class RenderAllOutcome

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

How the last app-wide "render all pages" job ended.

```csharp
public sealed record RenderAllOutcome : IEquatable<RenderAllOutcome>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RenderAllOutcome](DndMcpAICsharpFun.Features.Admin.Books.RenderAllOutcome.md)

#### Implements

[IEquatable<RenderAllOutcome\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllOutcome__ctor_System_Boolean_System_String_System_DateTimeOffset_"></a> RenderAllOutcome\(bool, string, DateTimeOffset\)

How the last app-wide "render all pages" job ended.

```csharp
public RenderAllOutcome(bool Ok, string Message, DateTimeOffset EndedAt)
```

#### Parameters

`Ok` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Message` [string](https://learn.microsoft.com/dotnet/api/system.string)

`EndedAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllOutcome_EndedAt"></a> EndedAt

```csharp
public DateTimeOffset EndedAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllOutcome_Message"></a> Message

```csharp
public string Message { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllOutcome_Ok"></a> Ok

```csharp
public bool Ok { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

