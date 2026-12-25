# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterGrouping"></a> Class MonsterGrouping

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Presentation-only grouping of a flat `MonsterRef` list (in which quantity is
expressed as repeated entries) into per-id counts, so chat text and the encounter panel can
render "8× Goblin" without the assessed set ever leaving its flat, per-combatant form.

```csharp
public static class MonsterGrouping
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterGrouping](DndMcpAICsharpFun.Features.Encounters.MonsterGrouping.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterGrouping_CrText_System_Double_"></a> CrText\(double\)

A challenge rating as the stat blocks print it: 1/8, 1/4, 1/2 or a whole number.

```csharp
public static string CrText(double cr)
```

#### Parameters

`cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterGrouping_Describe_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__"></a> Describe\(IReadOnlyList<MonsterRef\>\)

Renders the grouped counts as "1× Hobgoblin, 8× Goblin".

```csharp
public static string Describe(IReadOnlyList<MonsterRef> monsters)
```

#### Parameters

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterGrouping_Group_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__"></a> Group\(IReadOnlyList<MonsterRef\>\)

Groups by `Id`, preserving first-appearance order.

```csharp
public static IReadOnlyList<MonsterCount> Group(IReadOnlyList<MonsterRef> monsters)
```

#### Parameters

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterCount](DndMcpAICsharpFun.Features.Encounters.MonsterCount.md)\>

