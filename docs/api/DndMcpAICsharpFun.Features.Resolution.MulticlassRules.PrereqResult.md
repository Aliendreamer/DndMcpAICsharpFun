# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_PrereqResult"></a> Class MulticlassRules.PrereqResult

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record MulticlassRules.PrereqResult : IEquatable<MulticlassRules.PrereqResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassRules.PrereqResult](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.PrereqResult.md)

#### Implements

[IEquatable<MulticlassRules.PrereqResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_PrereqResult__ctor_System_Boolean_System_String_"></a> PrereqResult\(bool, string\)

```csharp
public PrereqResult(bool Allowed, string Reason)
```

#### Parameters

`Allowed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_PrereqResult_Allowed"></a> Allowed

```csharp
public bool Allowed { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_PrereqResult_Reason"></a> Reason

```csharp
public string Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

