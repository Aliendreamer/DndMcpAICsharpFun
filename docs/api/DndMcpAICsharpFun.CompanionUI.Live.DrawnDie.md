# <a id="DndMcpAICsharpFun_CompanionUI_Live_DrawnDie"></a> Class DrawnDie

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One die the box draws: its size and the face the server rolled.

```csharp
public sealed record DrawnDie : IEquatable<DrawnDie>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DrawnDie](DndMcpAICsharpFun.CompanionUI.Live.DrawnDie.md)

#### Implements

[IEquatable<DrawnDie\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DrawnDie__ctor_System_Int32_System_Int32_"></a> DrawnDie\(int, int\)

One die the box draws: its size and the face the server rolled.

```csharp
public DrawnDie(int Sides, int Face)
```

#### Parameters

`Sides` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DrawnDie_Face"></a> Face

```csharp
public int Face { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DrawnDie_Sides"></a> Sides

```csharp
public int Sides { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

