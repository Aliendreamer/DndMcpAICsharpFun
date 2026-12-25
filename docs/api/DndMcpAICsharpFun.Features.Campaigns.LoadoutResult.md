# <a id="DndMcpAICsharpFun_Features_Campaigns_LoadoutResult"></a> Class LoadoutResult

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The outcome of a loadout change: `Error` is null on success (`Id` is the loadout), else
the refusal message.

```csharp
public sealed record LoadoutResult : IEquatable<LoadoutResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)

#### Implements

[IEquatable<LoadoutResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_LoadoutResult__ctor_System_Nullable_System_Int64__System_String_"></a> LoadoutResult\(long?, string?\)

The outcome of a loadout change: `Error` is null on success (`Id` is the loadout), else
the refusal message.

```csharp
public LoadoutResult(long? Id, string? Error)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_LoadoutResult_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_LoadoutResult_Id"></a> Id

```csharp
public long? Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

