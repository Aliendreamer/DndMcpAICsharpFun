# <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue"></a> Class AsiValue

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads the stored <code>asi</code> choice value: <code>feat:Name|picks</code> or ability increases like <code>CHA+1,CON+1</code>.

```csharp
public static class AsiValue
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AsiValue](DndMcpAICsharpFun.Features.LevelUp.AsiValue.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue_FeatPrefix"></a> FeatPrefix

```csharp
public const string FeatPrefix = "feat:"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue_ModeAbilities11"></a> ModeAbilities11

```csharp
public const string ModeAbilities11 = "abilities11"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue_ModeAbilities2"></a> ModeAbilities2

```csharp
public const string ModeAbilities2 = "abilities2"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue_ModeFeat"></a> ModeFeat

```csharp
public const string ModeFeat = "feat"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue_AbilityIncreases_System_String_"></a> AbilityIncreases\(string\)

The ability increases of a plain pick (tokens split on <code>,</code> and <code>|</code>, keys upper-cased);
null for a feat pick. Tokens that are not an ability increase are ignored.

```csharp
public static IReadOnlyDictionary<string, int>? AbilityIncreases(string value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue_ToState_System_String_"></a> ToState\(string\)

The wizard's fields for a stored <code>asi</code> value, so an answer made earlier (a build pre-fill) shows in the panel.

```csharp
public static AsiPick ToState(string value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [AsiPick](DndMcpAICsharpFun.Features.LevelUp.AsiPick.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiValue_TryFeatName_System_String_System_String__"></a> TryFeatName\(string, out string\)

True when the value is a feat pick; <code class="paramref">name</code> is the feat name only (no ability sub-picks).

```csharp
public static bool TryFeatName(string value, out string name)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

