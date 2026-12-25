# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MagicItemFields"></a> Class MagicItemFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record MagicItemFields : IEquatable<MagicItemFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicItemFields](DndMcpAICsharpFun.Domain.Entities.Fields.MagicItemFields.md)

#### Implements

[IEquatable<MagicItemFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MagicItemFields__ctor_System_String_System_String_System_String_System_String_"></a> MagicItemFields\(string, string, string, string\)

```csharp
public MagicItemFields(string Rarity, string ItemCategory, string Attunement, string Description)
```

#### Parameters

`Rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ItemCategory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Attunement` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MagicItemFields_Attunement"></a> Attunement

```csharp
public string Attunement { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MagicItemFields_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MagicItemFields_ItemCategory"></a> ItemCategory

```csharp
public string ItemCategory { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_MagicItemFields_Rarity"></a> Rarity

```csharp
public string Rarity { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

