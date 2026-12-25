# <a id="DndMcpAICsharpFun_CompanionUI_Live_TypingIn"></a> Struct TypingIn

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The field being typed in: which one, on which fighter.

```csharp
public readonly record struct TypingIn : IEquatable<TypingIn>
```

#### Implements

[IEquatable<TypingIn\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TypingIn__ctor_System_Int64_DndMcpAICsharpFun_CompanionUI_Live_PlayerField_"></a> TypingIn\(long, PlayerField\)

The field being typed in: which one, on which fighter.

```csharp
public TypingIn(long FighterId, PlayerField Field)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Field` [PlayerField](DndMcpAICsharpFun.CompanionUI.Live.PlayerField.md)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TypingIn_Field"></a> Field

```csharp
public PlayerField Field { get; init; }
```

#### Property Value

 [PlayerField](DndMcpAICsharpFun.CompanionUI.Live.PlayerField.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TypingIn_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

