# <a id="DndMcpAICsharpFun_Domain_Entities_PackageItem"></a> Class PackageItem

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

One line of a package. The name is an item of the book's edition where there is one, else the book's words.

```csharp
public sealed record PackageItem : IEquatable<PackageItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PackageItem](DndMcpAICsharpFun.Domain.Entities.PackageItem.md)

#### Implements

[IEquatable<PackageItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageItem__ctor_System_String_System_Int32_"></a> PackageItem\(string, int\)

One line of a package. The name is an item of the book's edition where there is one, else the book's words.

```csharp
public PackageItem(string Name, int Quantity)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Quantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageItem_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageItem_Quantity"></a> Quantity

```csharp
public int Quantity { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

