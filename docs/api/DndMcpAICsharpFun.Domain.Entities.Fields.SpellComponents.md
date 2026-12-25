# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellComponents"></a> Class SpellComponents

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellComponents : IEquatable<SpellComponents>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellComponents](DndMcpAICsharpFun.Domain.Entities.Fields.SpellComponents.md)

#### Implements

[IEquatable<SpellComponents\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellComponents__ctor_System_Boolean_System_Boolean_System_Nullable_System_Text_Json_JsonElement__"></a> SpellComponents\(bool, bool, JsonElement?\)

```csharp
public SpellComponents(bool V = false, bool S = false, JsonElement? M = null)
```

#### Parameters

`V` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`S` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`M` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellComponents_M"></a> M

```csharp
public JsonElement? M { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellComponents_S"></a> S

```csharp
public bool S { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellComponents_V"></a> V

```csharp
public bool V { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

