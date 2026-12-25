# <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo"></a> Class SpellInfo

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A spell as the books print it, for the hero page popup. <code>Level</code> 0 is a cantrip.

```csharp
public sealed record SpellInfo : IEquatable<SpellInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)

#### Implements

[IEquatable<SpellInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo__ctor_System_String_System_Int32_System_String_System_String_System_String_System_String_System_String_System_String_System_String_"></a> SpellInfo\(string, int, string, string, string, string, string, string, string\)

A spell as the books print it, for the hero page popup. <code>Level</code> 0 is a cantrip.

```csharp
public SpellInfo(string Name, int Level, string School, string CastingTime, string Range, string Components, string Duration, string Text, string Source)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`School` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CastingTime` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Range` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Components` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Duration` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_CastingTime"></a> CastingTime

```csharp
public string CastingTime { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_Components"></a> Components

```csharp
public string Components { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_Duration"></a> Duration

```csharp
public string Duration { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_Range"></a> Range

```csharp
public string Range { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_School"></a> School

```csharp
public string School { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfo_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

