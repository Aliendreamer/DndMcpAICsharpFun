# <a id="DndMcpAICsharpFun_Domain_Entities_ProvenancePage"></a> Class ProvenancePage

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ProvenancePage : IEquatable<ProvenancePage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProvenancePage](DndMcpAICsharpFun.Domain.Entities.ProvenancePage.md)

#### Implements

[IEquatable<ProvenancePage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_ProvenancePage__ctor_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PageBox__"></a> ProvenancePage\(int, IReadOnlyList<PageBox\>\)

```csharp
public ProvenancePage(int Page, IReadOnlyList<PageBox> Boxes)
```

#### Parameters

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Boxes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PageBox](DndMcpAICsharpFun.Domain.Entities.PageBox.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_ProvenancePage_Boxes"></a> Boxes

```csharp
public IReadOnlyList<PageBox> Boxes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PageBox](DndMcpAICsharpFun.Domain.Entities.PageBox.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_ProvenancePage_Page"></a> Page

```csharp
public int Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

