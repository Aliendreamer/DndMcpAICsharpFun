# <a id="DndMcpAICsharpFun_Features_LevelUp_MysticArcanum"></a> Class MysticArcanum

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The Warlock's Mystic Arcanum: one spell of level 6 to 9, gained at class levels 11, 13, 15 and 17.

```csharp
public static class MysticArcanum
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MysticArcanum](DndMcpAICsharpFun.Features.LevelUp.MysticArcanum.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_MysticArcanum_SpellLevelAt_System_String_System_Int32_"></a> SpellLevelAt\(string, int\)

The arcanum spell level gained at this class level, or null when the class gains none there.

```csharp
public static int? SpellLevelAt(string className, int classLevel)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`classLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

