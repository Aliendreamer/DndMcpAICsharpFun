# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock"></a> Class MonsterBlock

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record MonsterBlock : IEquatable<MonsterBlock>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)

#### Implements

[IEquatable<MonsterBlock\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__"></a> MonsterBlock\(string, IReadOnlyList<JsonElement\>?\)

```csharp
public MonsterBlock(string Name, IReadOnlyList<JsonElement>? Entries = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock_Entries"></a> Entries

```csharp
public IReadOnlyList<JsonElement>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MonsterBlock_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

