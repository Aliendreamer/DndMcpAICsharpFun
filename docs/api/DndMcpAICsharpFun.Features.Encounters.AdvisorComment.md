# <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorComment"></a> Class AdvisorComment

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A comment, or the reason there is none.

```csharp
public sealed record AdvisorComment : IEquatable<AdvisorComment>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AdvisorComment](DndMcpAICsharpFun.Features.Encounters.AdvisorComment.md)

#### Implements

[IEquatable<AdvisorComment\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorComment__ctor_System_String_System_String_"></a> AdvisorComment\(string?, string?\)

A comment, or the reason there is none.

```csharp
public AdvisorComment(string? Text, string? Error)
```

#### Parameters

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorComment_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorComment_Text"></a> Text

```csharp
public string? Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

