# <a id="DndMcpAICsharpFun_Features_Chat_CardAbility"></a> Class CardAbility

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

A monster's ability score and its modifier ("STR", 8, "-1").

```csharp
public sealed record CardAbility : IEquatable<CardAbility>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CardAbility](DndMcpAICsharpFun.Features.Chat.CardAbility.md)

#### Implements

[IEquatable<CardAbility\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_CardAbility__ctor_System_String_System_Int32_System_String_"></a> CardAbility\(string, int, string\)

A monster's ability score and its modifier ("STR", 8, "-1").

```csharp
public CardAbility(string Label, int Score, string Modifier)
```

#### Parameters

`Label` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Score` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Modifier` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_CardAbility_Label"></a> Label

```csharp
public string Label { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_CardAbility_Modifier"></a> Modifier

```csharp
public string Modifier { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_CardAbility_Score"></a> Score

```csharp
public int Score { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

