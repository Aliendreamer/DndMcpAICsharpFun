# <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant"></a> Class OpenGrant

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A grant the book leaves to the player ("two languages of your choice"). <code>Kind</code> is "Language",
"Tool", "Skill" or "Feat"; <code>Hint</code> is the book's own list text, if any. <code>From</code> is the list the picks come
from when the books or the rules fix one (a "choose" block, the 18 skills); null means the form takes free text.
<code>Category</code> is a feat category code ("O" = origin) for Feat grants; null means any feat.

```csharp
public sealed record OpenGrant : IEquatable<OpenGrant>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)

#### Implements

[IEquatable<OpenGrant\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant__ctor_System_String_System_Int32_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_String_System_Nullable_DndMcpAICsharpFun_Features_LevelUp_OpenGrantPool__"></a> OpenGrant\(string, int, string, IReadOnlyList<string\>?, string?, OpenGrantPool?\)

A grant the book leaves to the player ("two languages of your choice"). <code>Kind</code> is "Language",
"Tool", "Skill" or "Feat"; <code>Hint</code> is the book's own list text, if any. <code>From</code> is the list the picks come
from when the books or the rules fix one (a "choose" block, the 18 skills); null means the form takes free text.
<code>Category</code> is a feat category code ("O" = origin) for Feat grants; null means any feat.

```csharp
public OpenGrant(string Kind, int Count, string Hint, IReadOnlyList<string>? From = null, string? Category = null, OpenGrantPool? Pool = null)
```

#### Parameters

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Hint` [string](https://learn.microsoft.com/dotnet/api/system.string)

`From` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Category` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Pool` [OpenGrantPool](DndMcpAICsharpFun.Features.LevelUp.OpenGrantPool.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant_Category"></a> Category

```csharp
public string? Category { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant_From"></a> From

```csharp
public IReadOnlyList<string>? From { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant_Hint"></a> Hint

```csharp
public string Hint { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrant_Pool"></a> Pool

```csharp
public OpenGrantPool? Pool { get; init; }
```

#### Property Value

 [OpenGrantPool](DndMcpAICsharpFun.Features.LevelUp.OpenGrantPool.md)?

