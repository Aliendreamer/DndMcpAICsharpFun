# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDurationItem"></a> Class SpellDurationItem

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellDurationItem : IEquatable<SpellDurationItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellDurationItem](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDurationItem.md)

#### Implements

[IEquatable<SpellDurationItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDurationItem__ctor_System_String_System_Nullable_System_Text_Json_JsonElement__System_Boolean_"></a> SpellDurationItem\(string, JsonElement?, bool\)

```csharp
public SpellDurationItem(string Type, JsonElement? Duration = null, bool Concentration = false)
```

#### Parameters

`Type` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Duration` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Concentration` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDurationItem_Concentration"></a> Concentration

```csharp
public bool Concentration { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDurationItem_Duration"></a> Duration

```csharp
public JsonElement? Duration { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SpellDurationItem_Type"></a> Type

```csharp
public string Type { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

