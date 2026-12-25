# <a id="DndMcpAICsharpFun_Features_Resolution_StructuredFactProjector"></a> Class StructuredFactProjector

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Projects `CanonicalJsonFile` tables and choice-sets into the
`StructuredTable` / `StructuredTableRow` / `ChoiceSetRow`
Postgres entities, <code>featureUses</code> into `FeatureUseRow` and the weights of the book's items into
`ItemWeightRow`, and the starting packages with the magic item guide.  Each call is idempotent: rows are deleted and re-inserted so a second
call with the same file produces the same DB state. Tables/choice-sets dropped from the file
(relative to a prior projection) are removed from the DB as well, so orphans do not accumulate.

```csharp
public sealed class StructuredFactProjector
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StructuredFactProjector](DndMcpAICsharpFun.Features.Resolution.StructuredFactProjector.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_StructuredFactProjector__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Ingestion_Tracking_IBookListInvalidator__"></a> StructuredFactProjector\(IDbContextFactory<AppDbContext\>, IEnumerable<IBookListInvalidator\>?\)

Projects `CanonicalJsonFile` tables and choice-sets into the
`StructuredTable` / `StructuredTableRow` / `ChoiceSetRow`
Postgres entities, <code>featureUses</code> into `FeatureUseRow` and the weights of the book's items into
`ItemWeightRow`, and the starting packages with the magic item guide.  Each call is idempotent: rows are deleted and re-inserted so a second
call with the same file produces the same DB state. Tables/choice-sets dropped from the file
(relative to a prior projection) are removed from the DB as well, so orphans do not accumulate.

```csharp
public StructuredFactProjector(IDbContextFactory<AppDbContext> dbf, IEnumerable<IBookListInvalidator>? invalidators = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`invalidators` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[IBookListInvalidator](DndMcpAICsharpFun.Features.Ingestion.Tracking.IBookListInvalidator.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_StructuredFactProjector_ProjectAsync_DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_System_Threading_CancellationToken_"></a> ProjectAsync\(CanonicalJsonFile, CancellationToken\)

```csharp
public Task<(int Tables, int Rows, int ChoiceSets, int FeatureUses, int ItemWeights, int StartingEquipment)> ProjectAsync(CanonicalJsonFile file, CancellationToken ct)
```

#### Parameters

`file` [CanonicalJsonFile](DndMcpAICsharpFun.Domain.Entities.CanonicalJsonFile.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([int](https://learn.microsoft.com/dotnet/api/system.int32) [Tables](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32,system.int32,system.int32,system.int32,system.int32\-.tables), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Rows](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32,system.int32,system.int32,system.int32,system.int32\-.rows), [int](https://learn.microsoft.com/dotnet/api/system.int32) [ChoiceSets](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32,system.int32,system.int32,system.int32,system.int32\-.choicesets), [int](https://learn.microsoft.com/dotnet/api/system.int32) [FeatureUses](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32,system.int32,system.int32,system.int32,system.int32\-.featureuses), [int](https://learn.microsoft.com/dotnet/api/system.int32) [ItemWeights](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32,system.int32,system.int32,system.int32,system.int32\-.itemweights), [int](https://learn.microsoft.com/dotnet/api/system.int32) [StartingEquipment](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32,system.int32,system.int32,system.int32,system.int32\-.startingequipment)\)\>

