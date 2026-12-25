# <a id="DndMcpAICsharpFun_Features_Campaigns_RolledDieLog"></a> Class RolledDieLog

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

One die of a table roll in the log; <code>Kept</code> is false for the d20 that advantage or disadvantage dropped.

```csharp
public sealed record RolledDieLog : IEquatable<RolledDieLog>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RolledDieLog](DndMcpAICsharpFun.Features.Campaigns.RolledDieLog.md)

#### Implements

[IEquatable<RolledDieLog\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_RolledDieLog__ctor_System_Int32_System_Int32_System_Boolean_"></a> RolledDieLog\(int, int, bool\)

One die of a table roll in the log; <code>Kept</code> is false for the d20 that advantage or disadvantage dropped.

```csharp
public RolledDieLog(int Size, int Face, bool Kept)
```

#### Parameters

`Size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Kept` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_RolledDieLog_Face"></a> Face

```csharp
public int Face { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RolledDieLog_Kept"></a> Kept

```csharp
public bool Kept { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RolledDieLog_Size"></a> Size

```csharp
public int Size { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

