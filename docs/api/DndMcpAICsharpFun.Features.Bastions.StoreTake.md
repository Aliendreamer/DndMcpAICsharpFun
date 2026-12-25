# <a id="DndMcpAICsharpFun_Features_Bastions_StoreTake"></a> Class StoreTake

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

The Stores after one unit was taken (or an error: not found, stale, or the item is gone) and the row's new version.

```csharp
public sealed record StoreTake : IEquatable<StoreTake>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StoreTake](DndMcpAICsharpFun.Features.Bastions.StoreTake.md)

#### Implements

[IEquatable<StoreTake\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_StoreTake__ctor_System_Collections_Generic_List_DndMcpAICsharpFun_Domain_StoreItem__System_UInt32_System_String_"></a> StoreTake\(List<StoreItem\>?, uint, string?\)

The Stores after one unit was taken (or an error: not found, stale, or the item is gone) and the row's new version.

```csharp
public StoreTake(List<StoreItem>? Stores, uint Version, string? Error)
```

#### Parameters

`Stores` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[StoreItem](DndMcpAICsharpFun.Domain.StoreItem.md)\>?

`Version` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_StoreTake_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_StoreTake_Stores"></a> Stores

```csharp
public List<StoreItem>? Stores { get; init; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[StoreItem](DndMcpAICsharpFun.Domain.StoreItem.md)\>?

### <a id="DndMcpAICsharpFun_Features_Bastions_StoreTake_Version"></a> Version

```csharp
public uint Version { get; init; }
```

#### Property Value

 [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

