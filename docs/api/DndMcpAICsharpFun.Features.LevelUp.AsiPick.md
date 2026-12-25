# <a id="DndMcpAICsharpFun_Features_LevelUp_AsiPick"></a> Class AsiPick

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Mode (abilities2, abilities11 or feat) and the fields of one ability increase or feat pick.

```csharp
public sealed record AsiPick : IEquatable<AsiPick>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AsiPick](DndMcpAICsharpFun.Features.LevelUp.AsiPick.md)

#### Implements

[IEquatable<AsiPick\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiPick__ctor_System_String_System_String_System_String_System_String_"></a> AsiPick\(string, string, string, string\)

Mode (abilities2, abilities11 or feat) and the fields of one ability increase or feat pick.

```csharp
public AsiPick(string Mode, string First, string Second, string Feat)
```

#### Parameters

`Mode` [string](https://learn.microsoft.com/dotnet/api/system.string)

`First` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Second` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Feat` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiPick_Feat"></a> Feat

```csharp
public string Feat { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiPick_First"></a> First

```csharp
public string First { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiPick_Mode"></a> Mode

```csharp
public string Mode { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiPick_Second"></a> Second

```csharp
public string Second { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

