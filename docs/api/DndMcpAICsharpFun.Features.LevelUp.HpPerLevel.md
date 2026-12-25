# <a id="DndMcpAICsharpFun_Features_LevelUp_HpPerLevel"></a> Class HpPerLevel

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Extra hit points a feat, species, subrace or subclass gives for each level (the hand-added <code>hpPerLevel</code>
field): <code>Per</code> is "character" (every character level) or "class" (every level in the subclass's class).

```csharp
public sealed record HpPerLevel : IEquatable<HpPerLevel>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HpPerLevel](DndMcpAICsharpFun.Features.LevelUp.HpPerLevel.md)

#### Implements

[IEquatable<HpPerLevel\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_HpPerLevel__ctor_System_Int32_System_String_"></a> HpPerLevel\(int, string\)

Extra hit points a feat, species, subrace or subclass gives for each level (the hand-added <code>hpPerLevel</code>
field): <code>Per</code> is "character" (every character level) or "class" (every level in the subclass's class).

```csharp
public HpPerLevel(int Amount, string Per)
```

#### Parameters

`Amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Per` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_HpPerLevel_Amount"></a> Amount

```csharp
public int Amount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_HpPerLevel_Per"></a> Per

```csharp
public string Per { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_HpPerLevel_From_System_Text_Json_JsonElement_"></a> From\(JsonElement\)

Reads <code>{"amount": N, "per": "..."}</code> from an entity's <code>hpPerLevel</code> field; null when absent.

```csharp
public static HpPerLevel? From(JsonElement fields)
```

#### Parameters

`fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [HpPerLevel](DndMcpAICsharpFun.Features.LevelUp.HpPerLevel.md)?

