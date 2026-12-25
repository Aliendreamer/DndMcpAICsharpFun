# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PointChoice"></a> Class PointChoice

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

`Back` uses of the counter `Of` that can be taken.

```csharp
public sealed record PointChoice : IEquatable<PointChoice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PointChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.PointChoice.md)

#### Implements

[IEquatable<PointChoice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PointChoice__ctor_System_String_System_String_System_String_System_Int32_"></a> PointChoice\(string, string, string, int\)

`Back` uses of the counter `Of` that can be taken.

```csharp
public PointChoice(string Key, string Name, string Of, int Back)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Of` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Back` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PointChoice_Back"></a> Back

```csharp
public int Back { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PointChoice_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PointChoice_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PointChoice_Of"></a> Of

```csharp
public string Of { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

