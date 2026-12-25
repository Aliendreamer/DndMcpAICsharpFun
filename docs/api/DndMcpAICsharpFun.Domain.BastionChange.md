# <a id="DndMcpAICsharpFun_Domain_BastionChange"></a> Class BastionChange

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One saved change of the plan, shown on the History tab.

```csharp
public sealed record BastionChange : IEquatable<BastionChange>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionChange](DndMcpAICsharpFun.Domain.BastionChange.md)

#### Implements

[IEquatable<BastionChange\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_BastionChange__ctor_System_DateTime_System_String_"></a> BastionChange\(DateTime, string\)

One saved change of the plan, shown on the History tab.

```csharp
public BastionChange(DateTime At, string Summary)
```

#### Parameters

`At` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_BastionChange_At"></a> At

```csharp
public DateTime At { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_BastionChange_Summary"></a> Summary

```csharp
public string Summary { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

