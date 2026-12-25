# <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftItem"></a> Class GiftItem

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Gifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.md)  
Assembly: DndMcpAICsharpFun.dll  

A magic item the DM can give.

```csharp
public sealed record GiftItem : IEquatable<GiftItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GiftItem](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftItem.md)

#### Implements

[IEquatable<GiftItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftItem__ctor_System_String_System_String_System_String_"></a> GiftItem\(string, string, string\)

A magic item the DM can give.

```csharp
public GiftItem(string Name, string Kind, string Rarity)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftItem_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftItem_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftItem_Rarity"></a> Rarity

```csharp
public string Rarity { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

