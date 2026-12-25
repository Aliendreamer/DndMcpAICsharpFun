# <a id="DndMcpAICsharpFun_Domain_Entities_PackageChoice"></a> Class PackageChoice

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PackageChoice : IEquatable<PackageChoice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PackageChoice](DndMcpAICsharpFun.Domain.Entities.PackageChoice.md)

#### Implements

[IEquatable<PackageChoice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageChoice__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PackageOption__"></a> PackageChoice\(IReadOnlyList<PackageOption\>\)

```csharp
public PackageChoice(IReadOnlyList<PackageOption> Options)
```

#### Parameters

`Options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_PackageChoice_Options"></a> Options

```csharp
public IReadOnlyList<PackageOption> Options { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)\>

