# <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields"></a> Class AsiFields

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

What the player has filled in for an ability increase, a feat or an Epic Boon.

```csharp
public sealed record AsiFields : IEquatable<AsiFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AsiFields](DndMcpAICsharpFun.Features.LevelUp.AsiFields.md)

#### Implements

[IEquatable<AsiFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields__ctor_System_String_System_String_System_String_System_String_System_String_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__"></a> AsiFields\(string, string, string, string, string, int, IReadOnlyList<string\>?\)

What the player has filled in for an ability increase, a feat or an Epic Boon.

```csharp
public AsiFields(string Mode, string First = "", string Second = "", string Feat = "", string FeatAbility = "", int Alternative = 1, IReadOnlyList<string>? Picks = null)
```

#### Parameters

`Mode` [string](https://learn.microsoft.com/dotnet/api/system.string)

`First` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Second` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Feat` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FeatAbility` [string](https://learn.microsoft.com/dotnet/api/system.string)

The ability typed for a feat the books give no list for.

`Alternative` [int](https://learn.microsoft.com/dotnet/api/system.int32)

Which of the feat's ability alternatives, counted from 1.

`Picks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

The abilities picked for that alternative, by slot; an empty one is not picked yet.

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields_Alternative"></a> Alternative

Which of the feat's ability alternatives, counted from 1.

```csharp
public int Alternative { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields_Feat"></a> Feat

```csharp
public string Feat { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields_FeatAbility"></a> FeatAbility

The ability typed for a feat the books give no list for.

```csharp
public string FeatAbility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields_First"></a> First

```csharp
public string First { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields_Mode"></a> Mode

```csharp
public string Mode { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields_Picks"></a> Picks

The abilities picked for that alternative, by slot; an empty one is not picked yet.

```csharp
public IReadOnlyList<string>? Picks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiFields_Second"></a> Second

```csharp
public string Second { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

