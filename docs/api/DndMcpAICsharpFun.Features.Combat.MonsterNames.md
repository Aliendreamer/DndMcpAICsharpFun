# <a id="DndMcpAICsharpFun_Features_Combat_MonsterNames"></a> Class MonsterNames

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

Numbers monsters that share a name so a fight can tell the copies apart.

```csharp
public static class MonsterNames
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterNames](DndMcpAICsharpFun.Features.Combat.MonsterNames.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_MonsterNames_Number_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> Number\(IReadOnlyList<string\>, IReadOnlyList<string\>\)

Returns the joining names with duplicates numbered. A name already present in the fight (plain, or
followed by a number) counts as taken: numbering continues after the highest number present, and a plain
name present counts as number 1. Longer names such as "Goblin Boss" are not copies of "Goblin".

```csharp
public static IReadOnlyList<string> Number(IReadOnlyList<string> joining, IReadOnlyList<string> present)
```

#### Parameters

`joining` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`present` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

