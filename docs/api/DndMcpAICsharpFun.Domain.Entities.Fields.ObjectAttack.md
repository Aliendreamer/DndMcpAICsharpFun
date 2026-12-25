# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectAttack"></a> Class ObjectAttack

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

A named attack action for an `Object` (mirrors MonsterBlock).

```csharp
public sealed record ObjectAttack : IEquatable<ObjectAttack>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObjectAttack](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectAttack.md)

#### Implements

[IEquatable<ObjectAttack\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectAttack__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__"></a> ObjectAttack\(string, IReadOnlyList<JsonElement\>?\)

A named attack action for an `Object` (mirrors MonsterBlock).

```csharp
public ObjectAttack(string Name, IReadOnlyList<JsonElement>? Entries = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectAttack_Entries"></a> Entries

```csharp
public IReadOnlyList<JsonElement>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectAttack_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

