# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_ToolPick"></a> Class MulticlassRules.ToolPick

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

A "choose N tools of this kind" grant ("musical instrument").

```csharp
public sealed record MulticlassRules.ToolPick : IEquatable<MulticlassRules.ToolPick>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassRules.ToolPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.ToolPick.md)

#### Implements

[IEquatable<MulticlassRules.ToolPick\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_ToolPick__ctor_System_String_System_Int32_"></a> ToolPick\(string, int\)

A "choose N tools of this kind" grant ("musical instrument").

```csharp
public ToolPick(string Kind, int Count)
```

#### Parameters

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_ToolPick_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_ToolPick_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

