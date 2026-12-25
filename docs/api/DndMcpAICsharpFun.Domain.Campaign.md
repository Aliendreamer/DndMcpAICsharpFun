# <a id="DndMcpAICsharpFun_Domain_Campaign"></a> Class Campaign

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A table's campaign. Two properties govern retrieval scope and are deliberately SEPARATE concerns:
`Edition` is the RULES CANON (which grappling rule?), while `AllowedBookKeys`
is AVAILABILITY (is Ravnica in play?). Collapsing them breaks the common case — a 2024 table playing
in a 2014-era setting needs a 2024 edition and 2014-canon books at once, and thirteen of the sixteen
books in the corpus will never get a 2024 equivalent.

```csharp
public sealed record Campaign : IEquatable<Campaign>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Campaign](DndMcpAICsharpFun.Domain.Campaign.md)

#### Implements

[IEquatable<Campaign\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Campaign__ctor_System_Int64_System_Int64_System_String_System_String_System_DateTime_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_System_String__"></a> Campaign\(long, long, string, string, DateTime, string?, DndVersion, IReadOnlyList<string\>?\)

A table's campaign. Two properties govern retrieval scope and are deliberately SEPARATE concerns:
`Edition` is the RULES CANON (which grappling rule?), while `AllowedBookKeys`
is AVAILABILITY (is Ravnica in play?). Collapsing them breaks the common case — a 2024 table playing
in a 2014-era setting needs a 2024 edition and 2014-canon books at once, and thirteen of the sixteen
books in the corpus will never get a 2024 equivalent.

```csharp
public Campaign(long Id, long UserId, string Name, string Description, DateTime CreatedAt, string? Setting = null, DndVersion Edition = DndVersion.Edition2014, IReadOnlyList<string>? AllowedBookKeys = null)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CreatedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`AllowedBookKeys` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Campaign_AllowedBookKeys"></a> AllowedBookKeys

The source books available to this campaign, as <code>BookCatalog</code> KEYS — never display names,
which are the fragile identifier this codebase has already been burned by (a display-name
mismatch silently matched zero blocks). Keys are validated against the catalog on write, so an
unknown entry fails loud instead of matching nothing. Empty means no books are in scope.

```csharp
public IReadOnlyList<string> AllowedBookKeys { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Campaign_ArchivedAt"></a> ArchivedAt

Set when the Owner archives the campaign; an archived campaign is read-only.

```csharp
public DateTime? ArchivedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Domain_Campaign_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_Campaign_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Campaign_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Domain_Campaign_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_Campaign_IsPublic"></a> IsPublic

Anyone signed in may read the party, heroes, Bastions and Everyone notes without joining.

```csharp
public bool IsPublic { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Campaign_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Campaign_Setting"></a> Setting

```csharp
public string? Setting { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Campaign_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_Campaign_UsesBastions"></a> UsesBastions

The table plays with 2024 Bastions (only meaningful for a 2024 campaign).

```csharp
public bool UsesBastions { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Campaign_UsesEncumbrance"></a> UsesEncumbrance

The table plays with the variant Encumbrance (only meaningful for a 2014 campaign).

```csharp
public bool UsesEncumbrance { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

