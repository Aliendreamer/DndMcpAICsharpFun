# <a id="DndMcpAICsharpFun_Features_LevelUp_ClassOption"></a> Class ClassOption

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A class the hero could take a level in, and why not when it is closed ("needs Charisma 13").

```csharp
public sealed record ClassOption : IEquatable<ClassOption>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ClassOption](DndMcpAICsharpFun.Features.LevelUp.ClassOption.md)

#### Implements

[IEquatable<ClassOption\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassOption__ctor_System_String_System_Boolean_System_String_"></a> ClassOption\(string, bool, string\)

A class the hero could take a level in, and why not when it is closed ("needs Charisma 13").

```csharp
public ClassOption(string Class, bool Allowed, string Reason)
```

#### Parameters

`Class` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Allowed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassOption_Allowed"></a> Allowed

```csharp
public bool Allowed { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassOption_Class"></a> Class

```csharp
public string Class { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassOption_Reason"></a> Reason

```csharp
public string Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

