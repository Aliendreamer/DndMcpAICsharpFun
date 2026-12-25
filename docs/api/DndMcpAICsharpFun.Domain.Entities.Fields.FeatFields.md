# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_FeatFields"></a> Class FeatFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record FeatFields : IEquatable<FeatFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatFields](DndMcpAICsharpFun.Domain.Entities.Fields.FeatFields.md)

#### Implements

[IEquatable<FeatFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_FeatFields__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Text_Json_JsonElement__"></a> FeatFields\(IReadOnlyList<string\>, string, IReadOnlyList<string\>, JsonElement?\)

```csharp
public FeatFields(IReadOnlyList<string> Prerequisites, string Description, IReadOnlyList<string> Grants, JsonElement? HpPerLevel = null)
```

#### Parameters

`Prerequisites` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Grants` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`HpPerLevel` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_FeatFields_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_FeatFields_Grants"></a> Grants

```csharp
public IReadOnlyList<string> Grants { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_FeatFields_HpPerLevel"></a> HpPerLevel

```csharp
[JsonPropertyName("hpPerLevel")]
public JsonElement? HpPerLevel { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_FeatFields_Prerequisites"></a> Prerequisites

```csharp
public IReadOnlyList<string> Prerequisites { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

