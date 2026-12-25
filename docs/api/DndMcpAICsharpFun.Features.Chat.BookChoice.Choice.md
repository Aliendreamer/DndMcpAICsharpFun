# <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_Choice"></a> Class BookChoice.Choice

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

The book the player picked, with the note for the model.

```csharp
public sealed record BookChoice.Choice : IEquatable<BookChoice.Choice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookChoice.Choice](DndMcpAICsharpFun.Features.Chat.BookChoice.Choice.md)

#### Implements

[IEquatable<BookChoice.Choice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_Choice__ctor_System_String_System_String_"></a> Choice\(string, string\)

The book the player picked, with the note for the model.

```csharp
public Choice(string Note, string Title)
```

#### Parameters

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_Choice_Note"></a> Note

```csharp
public string Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_Choice_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

