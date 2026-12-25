# <a id="DndMcpAICsharpFun_Domain_PendingWork"></a> Class PendingWork

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

Work in progress at a facility: the item lands in Stores on the turn whose day reaches `ReadyDay`.

```csharp
public sealed record PendingWork : IEquatable<PendingWork>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PendingWork](DndMcpAICsharpFun.Domain.PendingWork.md)

#### Implements

[IEquatable<PendingWork\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_PendingWork__ctor_System_String_System_String_System_Int32_System_Int32_"></a> PendingWork\(string, string, int, int\)

Work in progress at a facility: the item lands in Stores on the turn whose day reaches `ReadyDay`.

```csharp
public PendingWork(string Facility, string ProduceName, int Quantity, int ReadyDay)
```

#### Parameters

`Facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ProduceName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Quantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ReadyDay` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_PendingWork_Facility"></a> Facility

```csharp
public string Facility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PendingWork_ProduceName"></a> ProduceName

```csharp
public string ProduceName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PendingWork_Quantity"></a> Quantity

```csharp
public int Quantity { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_PendingWork_ReadyDay"></a> ReadyDay

```csharp
public int ReadyDay { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

