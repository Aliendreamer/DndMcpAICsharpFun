# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ResolutionArtifacts"></a> Class ResolutionArtifacts

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ResolutionArtifacts : IEquatable<ResolutionArtifacts>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ResolutionArtifacts](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ResolutionArtifacts.md)

#### Implements

[IEquatable<ResolutionArtifacts\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ResolutionArtifacts__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalTable__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceSet__"></a> ResolutionArtifacts\(IReadOnlyList<CanonicalTable\>, IReadOnlyList<CanonicalChoiceSet\>\)

```csharp
public ResolutionArtifacts(IReadOnlyList<CanonicalTable> Tables, IReadOnlyList<CanonicalChoiceSet> ChoiceSets)
```

#### Parameters

`Tables` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)\>

`ChoiceSets` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalChoiceSet](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceSet.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ResolutionArtifacts_ChoiceSets"></a> ChoiceSets

```csharp
public IReadOnlyList<CanonicalChoiceSet> ChoiceSets { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalChoiceSet](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceSet.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ResolutionArtifacts_Tables"></a> Tables

```csharp
public IReadOnlyList<CanonicalTable> Tables { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)\>

