# <a id="DndMcpAICsharpFun_Features_Chat_AskedBook"></a> Class AskedBook

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

A book offered to the player, with the id of that book's copy of the named thing.

```csharp
public sealed record AskedBook : IEquatable<AskedBook>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)

#### Implements

[IEquatable<AskedBook\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_AskedBook__ctor_System_String_System_String_System_String_"></a> AskedBook\(string, string, string\)

A book offered to the player, with the id of that book's copy of the named thing.

```csharp
public AskedBook(string Key, string Title, string EntityId)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_AskedBook_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_AskedBook_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_AskedBook_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

