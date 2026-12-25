# <a id="DndMcpAICsharpFun_Features_Maps_MapRefused"></a> Class MapRefused

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

The map was not added; a null <code class="paramref">Reason</code> means the user may not add one there.

```csharp
public sealed record MapRefused : IEquatable<MapRefused>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapRefused](DndMcpAICsharpFun.Features.Maps.MapRefused.md)

#### Implements

[IEquatable<MapRefused\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapRefused__ctor_System_String_"></a> MapRefused\(string?\)

The map was not added; a null <code class="paramref">Reason</code> means the user may not add one there.

```csharp
public MapRefused(string? Reason)
```

#### Parameters

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_MapRefused_Reason"></a> Reason

```csharp
public string? Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

