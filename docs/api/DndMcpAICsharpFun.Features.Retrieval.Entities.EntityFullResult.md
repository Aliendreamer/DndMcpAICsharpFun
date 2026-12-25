# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityFullResult"></a> Class EntityFullResult

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EntityFullResult : IEquatable<EntityFullResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityFullResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityFullResult.md)

#### Implements

[IEquatable<EntityFullResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityFullResult__ctor_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> EntityFullResult\(EntityEnvelope\)

```csharp
public EntityFullResult(EntityEnvelope Envelope)
```

#### Parameters

`Envelope` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityFullResult_Envelope"></a> Envelope

```csharp
public EntityEnvelope Envelope { get; init; }
```

#### Property Value

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

