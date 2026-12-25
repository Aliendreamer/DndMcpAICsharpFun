# <a id="DndMcpAICsharpFun_Features_Maps_LibraryMapView"></a> Class LibraryMapView

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record LibraryMapView : IEquatable<LibraryMapView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LibraryMapView](DndMcpAICsharpFun.Features.Maps.LibraryMapView.md)

#### Implements

[IEquatable<LibraryMapView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_LibraryMapView__ctor_System_Int64_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Maps_MapUse__"></a> LibraryMapView\(long, string, IReadOnlyList<MapUse\>\)

```csharp
public LibraryMapView(long Id, string Name, IReadOnlyList<MapUse> UsedIn)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`UsedIn` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MapUse](DndMcpAICsharpFun.Features.Maps.MapUse.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_LibraryMapView_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Maps_LibraryMapView_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_LibraryMapView_UsedIn"></a> UsedIn

```csharp
public IReadOnlyList<MapUse> UsedIn { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MapUse](DndMcpAICsharpFun.Features.Maps.MapUse.md)\>

