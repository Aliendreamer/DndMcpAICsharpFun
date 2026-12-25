# <a id="DndMcpAICsharpFun_Features_Maps_LibraryPage"></a> Class LibraryPage

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of a library, newest first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public sealed record LibraryPage : IEquatable<LibraryPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LibraryPage](DndMcpAICsharpFun.Features.Maps.LibraryPage.md)

#### Implements

[IEquatable<LibraryPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_LibraryPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Maps_LibraryMapView__System_Boolean_"></a> LibraryPage\(IReadOnlyList<LibraryMapView\>, bool\)

One page of a library, newest first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public LibraryPage(IReadOnlyList<LibraryMapView> Maps, bool HasOlder)
```

#### Parameters

`Maps` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LibraryMapView](DndMcpAICsharpFun.Features.Maps.LibraryMapView.md)\>

`HasOlder` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_LibraryPage_HasOlder"></a> HasOlder

```csharp
public bool HasOlder { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Maps_LibraryPage_Maps"></a> Maps

```csharp
public IReadOnlyList<LibraryMapView> Maps { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LibraryMapView](DndMcpAICsharpFun.Features.Maps.LibraryMapView.md)\>

