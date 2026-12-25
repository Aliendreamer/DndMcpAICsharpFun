# <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapChoices"></a> Class MapChoices

Namespace: [DndMcpAICsharpFun.Features.Maps.Generation](DndMcpAICsharpFun.Features.Maps.Generation.md)  
Assembly: DndMcpAICsharpFun.dll  

The words for each choice, on the page and in the prompt, and the size of each shape.

```csharp
public static class MapChoices
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapChoices](DndMcpAICsharpFun.Features.Maps.Generation.MapChoices.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapChoices_Label_DndMcpAICsharpFun_Features_Maps_Generation_MapKind_"></a> Label\(MapKind\)

Also the name a kept map gets until the DM changes it.

```csharp
public static string Label(this MapKind kind)
```

#### Parameters

`kind` [MapKind](DndMcpAICsharpFun.Features.Maps.Generation.MapKind.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapChoices_Label_DndMcpAICsharpFun_Features_Maps_Generation_MapPlace_"></a> Label\(MapPlace\)

```csharp
public static string Label(this MapPlace place)
```

#### Parameters

`place` [MapPlace](DndMcpAICsharpFun.Features.Maps.Generation.MapPlace.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapChoices_Label_DndMcpAICsharpFun_Features_Maps_Generation_MapLight_"></a> Label\(MapLight\)

```csharp
public static string Label(this MapLight light)
```

#### Parameters

`light` [MapLight](DndMcpAICsharpFun.Features.Maps.Generation.MapLight.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapChoices_Label_DndMcpAICsharpFun_Features_Maps_Generation_MapShape_"></a> Label\(MapShape\)

```csharp
public static string Label(this MapShape shape)
```

#### Parameters

`shape` [MapShape](DndMcpAICsharpFun.Features.Maps.Generation.MapShape.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapChoices_Size_DndMcpAICsharpFun_Features_Maps_Generation_MapShape_"></a> Size\(MapShape\)

```csharp
public static (int Width, int Height) Size(this MapShape shape)
```

#### Parameters

`shape` [MapShape](DndMcpAICsharpFun.Features.Maps.Generation.MapShape.md)

#### Returns

 \([int](https://learn.microsoft.com/dotnet/api/system.int32) [Width](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32\-.width), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Height](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32\-.height)\)

