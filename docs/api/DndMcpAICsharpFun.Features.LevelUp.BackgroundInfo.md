# <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo"></a> Class BackgroundInfo

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A background as the corpus has it.

```csharp
public sealed record BackgroundInfo : IEquatable<BackgroundInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundInfo](DndMcpAICsharpFun.Features.LevelUp.BackgroundInfo.md)

#### Implements

[IEquatable<BackgroundInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_LevelUp_OpenGrant__System_Collections_Generic_IReadOnlyList_System_String__System_String_"></a> BackgroundInfo\(string, IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>, string?, IReadOnlyList<OpenGrant\>?, IReadOnlyList<string\>?, string?\)

A background as the corpus has it.

```csharp
public BackgroundInfo(string Name, IReadOnlyList<string> Skills, IReadOnlyList<string> Tools, IReadOnlyList<string> Languages, string? FeatureName, IReadOnlyList<OpenGrant>? Open = null, IReadOnlyList<string>? AbilityOptions = null, string? OriginFeat = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Skills` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Tools` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Languages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`FeatureName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Open` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)\>?

`AbilityOptions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`OriginFeat` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_Abilities"></a> Abilities

The abilities the 2024 background lets the player raise (upper case); empty when the corpus has none.

```csharp
public IReadOnlyList<string> Abilities { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_AbilityOptions"></a> AbilityOptions

```csharp
public IReadOnlyList<string>? AbilityOptions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_FeatureName"></a> FeatureName

```csharp
public string? FeatureName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_Languages"></a> Languages

```csharp
public IReadOnlyList<string> Languages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_Open"></a> Open

```csharp
public IReadOnlyList<OpenGrant>? Open { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_OpenGrants"></a> OpenGrants

```csharp
public IReadOnlyList<OpenGrant> OpenGrants { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_OriginFeat"></a> OriginFeat

```csharp
public string? OriginFeat { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_Skills"></a> Skills

```csharp
public IReadOnlyList<string> Skills { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_BackgroundInfo_Tools"></a> Tools

```csharp
public IReadOnlyList<string> Tools { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

