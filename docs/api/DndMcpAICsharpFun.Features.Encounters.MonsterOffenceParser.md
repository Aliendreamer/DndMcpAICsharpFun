# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffenceParser"></a> Class MonsterOffenceParser

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads a monster's attack routine from the action text of its stat block, as our books print it ("+4 to hit … 7 (1d10 + 2)
piercing damage") or with 5etools' {@hit}/{@damage} tags: every action with an attack bonus is an attack whose damage is
all its damage dice (an "or" alternative for two hands is cut);
Multiattack names how many of which attack ("two attacks: one with its bite and one with its claws", "two Scimitar attacks")
or only a count ("makes three attacks", then the best single attack is used). Actions that need a saving throw (breath
weapons) are not counted. Null means nothing readable: the estimate then uses the CR table and marks the monster.

```csharp
public static class MonsterOffenceParser
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterOffenceParser](DndMcpAICsharpFun.Features.Encounters.MonsterOffenceParser.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffenceParser_Parse_DndMcpAICsharpFun_Domain_Entities_Fields_MonsterFields_"></a> Parse\(MonsterFields?\)

```csharp
public static MonsterOffence? Parse(MonsterFields? fields)
```

#### Parameters

`fields` [MonsterFields](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterFields.md)?

#### Returns

 [MonsterOffence](DndMcpAICsharpFun.Features.Encounters.MonsterOffence.md)?

