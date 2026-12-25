# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MigrationResult"></a> Class MigrationResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Overrides after migration, the (old, new) id moves made, and the ids left orphaned.

```csharp
public sealed record MigrationResult : IEquatable<MigrationResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MigrationResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.MigrationResult.md)

#### Implements

[IEquatable<MigrationResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MigrationResult__ctor_DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_System_Collections_Generic_IReadOnlyList_System_ValueTuple_System_String_System_String___System_Collections_Generic_IReadOnlyList_System_String__"></a> MigrationResult\(EntityOverrides, IReadOnlyList<\(string From, string To\)\>, IReadOnlyList<string\>\)

Overrides after migration, the (old, new) id moves made, and the ids left orphaned.

```csharp
public MigrationResult(EntityOverrides Overrides, IReadOnlyList<(string From, string To)> Moved, IReadOnlyList<string> Orphaned)
```

#### Parameters

`Overrides` [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

`Moved` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [From](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.from), [string](https://learn.microsoft.com/dotnet/api/system.string) [To](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.to)\)\>

`Orphaned` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MigrationResult_Moved"></a> Moved

```csharp
public IReadOnlyList<(string From, string To)> Moved { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [From](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.from), [string](https://learn.microsoft.com/dotnet/api/system.string) [To](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.to)\)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MigrationResult_Orphaned"></a> Orphaned

```csharp
public IReadOnlyList<string> Orphaned { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MigrationResult_Overrides"></a> Overrides

```csharp
public EntityOverrides Overrides { get; init; }
```

#### Property Value

 [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

