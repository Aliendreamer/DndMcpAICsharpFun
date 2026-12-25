# <a id="DndMcpAICsharpFun_Features_Bastions_TurnResult"></a> Class TurnResult

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

The outcome of `Resolve`: the turn record and the Bastion's new state, or an error
(then nothing changed).

```csharp
public sealed record TurnResult : IEquatable<TurnResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TurnResult](DndMcpAICsharpFun.Features.Bastions.TurnResult.md)

#### Implements

[IEquatable<TurnResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_TurnResult__ctor_DndMcpAICsharpFun_Domain_BastionTurnRecord_DndMcpAICsharpFun_Domain_Bastion_System_String_"></a> TurnResult\(BastionTurnRecord?, Bastion?, string?\)

The outcome of `Resolve`: the turn record and the Bastion's new state, or an error
(then nothing changed).

```csharp
public TurnResult(BastionTurnRecord? Record, Bastion? Updated, string? Error)
```

#### Parameters

`Record` [BastionTurnRecord](DndMcpAICsharpFun.Domain.BastionTurnRecord.md)?

`Updated` [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)?

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_TurnResult_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_TurnResult_Record"></a> Record

```csharp
public BastionTurnRecord? Record { get; init; }
```

#### Property Value

 [BastionTurnRecord](DndMcpAICsharpFun.Domain.BastionTurnRecord.md)?

### <a id="DndMcpAICsharpFun_Features_Bastions_TurnResult_Updated"></a> Updated

```csharp
public Bastion? Updated { get; init; }
```

#### Property Value

 [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)?

