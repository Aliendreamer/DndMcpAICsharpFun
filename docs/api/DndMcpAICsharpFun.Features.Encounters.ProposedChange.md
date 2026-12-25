# <a id="DndMcpAICsharpFun_Features_Encounters_ProposedChange"></a> Class ProposedChange

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One change the model asked for: add a monster, remove it (or some copies), or set its count. Names only.

```csharp
public sealed record ProposedChange : IEquatable<ProposedChange>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProposedChange](DndMcpAICsharpFun.Features.Encounters.ProposedChange.md)

#### Implements

[IEquatable<ProposedChange\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_ProposedChange__ctor_System_String_System_String_System_Nullable_System_Int32__"></a> ProposedChange\(string, string, int?\)

One change the model asked for: add a monster, remove it (or some copies), or set its count. Names only.

```csharp
public ProposedChange(string Op, string Monster, int? Count)
```

#### Parameters

`Op` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Monster` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_ProposedChange_Count"></a> Count

```csharp
public int? Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_ProposedChange_Monster"></a> Monster

```csharp
public string Monster { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_ProposedChange_Op"></a> Op

```csharp
public string Op { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

