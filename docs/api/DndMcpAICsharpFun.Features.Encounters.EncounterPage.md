# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterPage"></a> Class EncounterPage

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of saved encounters and how many match in all.

```csharp
public sealed record EncounterPage : IEquatable<EncounterPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterPage](DndMcpAICsharpFun.Features.Encounters.EncounterPage.md)

#### Implements

[IEquatable<EncounterPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_SavedEncounterView__System_Int32_"></a> EncounterPage\(IReadOnlyList<SavedEncounterView\>, int\)

One page of saved encounters and how many match in all.

```csharp
public EncounterPage(IReadOnlyList<SavedEncounterView> Items, int Total)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SavedEncounterView](DndMcpAICsharpFun.Features.Encounters.SavedEncounterView.md)\>

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterPage_Items"></a> Items

```csharp
public IReadOnlyList<SavedEncounterView> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SavedEncounterView](DndMcpAICsharpFun.Features.Encounters.SavedEncounterView.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterPage_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

