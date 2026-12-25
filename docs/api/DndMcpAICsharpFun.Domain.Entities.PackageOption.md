# <a id="DndMcpAICsharpFun_Domain_Entities_PackageOption"></a> Class PackageOption

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

One of the things a choice offers.

```csharp
public sealed record PackageOption : IEquatable<PackageOption>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)

#### Implements

[IEquatable<PackageOption\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageOption__ctor_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PackageItem__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PackagePick__System_Int32_System_String_"></a> PackageOption\(string?, IReadOnlyList<PackageItem\>?, IReadOnlyList<PackagePick\>?, int, string?\)

One of the things a choice offers.

```csharp
public PackageOption(string? Key = null, IReadOnlyList<PackageItem>? Items = null, IReadOnlyList<PackagePick>? Picks = null, int Copper = 0, string? Note = null)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)?

"A", "B", …; null when the choice has only this option.

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageItem](DndMcpAICsharpFun.Domain.Entities.PackageItem.md)\>?

`Picks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackagePick](DndMcpAICsharpFun.Domain.Entities.PackagePick.md)\>?

`Copper` [int](https://learn.microsoft.com/dotnet/api/system.int32)

The coins in it, in copper pieces.

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

What the book adds that the app can't hand out.

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageOption_Copper"></a> Copper

The coins in it, in copper pieces.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Copper { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageOption_Items"></a> Items

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<PackageItem>? Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageItem](DndMcpAICsharpFun.Domain.Entities.PackageItem.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageOption_Key"></a> Key

"A", "B", …; null when the choice has only this option.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageOption_Note"></a> Note

What the book adds that the app can't hand out.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageOption_Picks"></a> Picks

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<PackagePick>? Picks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackagePick](DndMcpAICsharpFun.Domain.Entities.PackagePick.md)\>?

