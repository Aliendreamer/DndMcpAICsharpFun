# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatureRef"></a> Class FeatureRef

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record FeatureRef : IEquatable<FeatureRef>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatureRef](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureRef.md)

#### Implements

[IEquatable<FeatureRef\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatureRef__ctor_System_String_System_String_System_Int32_"></a> FeatureRef\(string, string, int\)

```csharp
public FeatureRef(string Name, string Source, int Level)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatureRef_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatureRef_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatureRef_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

