# <a id="DndMcpAICsharpFun_Features_Bastions_GoldSpend"></a> Class GoldSpend

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

The Stores' gold, the History and the version after a spend, or an error.

```csharp
public sealed record GoldSpend : IEquatable<GoldSpend>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GoldSpend](DndMcpAICsharpFun.Features.Bastions.GoldSpend.md)

#### Implements

[IEquatable<GoldSpend\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_GoldSpend__ctor_System_String_System_Int32_System_Collections_Generic_List_DndMcpAICsharpFun_Domain_BastionChange__System_UInt32_"></a> GoldSpend\(string?, int, List<BastionChange\>, uint\)

The Stores' gold, the History and the version after a spend, or an error.

```csharp
public GoldSpend(string? Error, int StoreGold, List<BastionChange> History, uint Version)
```

#### Parameters

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`StoreGold` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`History` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionChange](DndMcpAICsharpFun.Domain.BastionChange.md)\>

`Version` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_GoldSpend_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_GoldSpend_History"></a> History

```csharp
public List<BastionChange> History { get; init; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionChange](DndMcpAICsharpFun.Domain.BastionChange.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_GoldSpend_StoreGold"></a> StoreGold

```csharp
public int StoreGold { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_GoldSpend_Version"></a> Version

```csharp
public uint Version { get; init; }
```

#### Property Value

 [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

