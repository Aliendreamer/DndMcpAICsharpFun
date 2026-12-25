# <a id="DndMcpAICsharpFun_Features_Combat_FightNames"></a> Class FightNames

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

The name a fight gets when nobody types one.

```csharp
public static class FightNames
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightNames](DndMcpAICsharpFun.Features.Combat.FightNames.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Combat_FightNames_Default"></a> Default

```csharp
public const string Default = "New fight"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_FightNames_ForEncounter_System_String_System_Boolean_"></a> ForEncounter\(string?, bool\)

The name of a fight started from an encounter. Players see a fight's name, so a hidden encounter's name (which says
what is coming) is never used.

```csharp
public static string ForEncounter(string? name, bool hidden)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

