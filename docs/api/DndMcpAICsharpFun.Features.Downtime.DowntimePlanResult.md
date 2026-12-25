# <a id="DndMcpAICsharpFun_Features_Downtime_DowntimePlanResult"></a> Class DowntimePlanResult

Namespace: [DndMcpAICsharpFun.Features.Downtime](DndMcpAICsharpFun.Features.Downtime.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record DowntimePlanResult : IEquatable<DowntimePlanResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DowntimePlanResult](DndMcpAICsharpFun.Features.Downtime.DowntimePlanResult.md)

#### Implements

[IEquatable<DowntimePlanResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Downtime_DowntimePlanResult__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Lore_CitedPassage__System_Collections_Generic_IReadOnlyCollection_System_String__"></a> DowntimePlanResult\(IReadOnlyList<CitedPassage\>, IReadOnlyCollection<string\>\)

```csharp
public DowntimePlanResult(IReadOnlyList<CitedPassage> Passages, IReadOnlyCollection<string> ScopedBooks)
```

#### Parameters

`Passages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

`ScopedBooks` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Downtime_DowntimePlanResult_Passages"></a> Passages

```csharp
public IReadOnlyList<CitedPassage> Passages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

### <a id="DndMcpAICsharpFun_Features_Downtime_DowntimePlanResult_ScopedBooks"></a> ScopedBooks

```csharp
public IReadOnlyCollection<string> ScopedBooks { get; init; }
```

#### Property Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

