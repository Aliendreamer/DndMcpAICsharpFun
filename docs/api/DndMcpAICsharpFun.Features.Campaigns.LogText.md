# <a id="DndMcpAICsharpFun_Features_Campaigns_LogText"></a> Class LogText

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

A log entry's words: its title (the label, or a fight's name; may be empty) and what happened.

```csharp
public sealed record LogText : IEquatable<LogText>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LogText](DndMcpAICsharpFun.Features.Campaigns.LogText.md)

#### Implements

[IEquatable<LogText\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_LogText__ctor_System_String_System_String_"></a> LogText\(string, string\)

A log entry's words: its title (the label, or a fight's name; may be empty) and what happened.

```csharp
public LogText(string Title, string Detail)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Detail` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_LogText_Detail"></a> Detail

```csharp
public string Detail { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_LogText_Line"></a> Line

The one line the log shows.

```csharp
public string Line { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_LogText_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

