# <a id="DndMcpAICsharpFun_Domain_OwnCounter"></a> Class OwnCounter

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A counter the player added, with its own rule of what each rest gives back.

```csharp
public sealed record OwnCounter : IEquatable<OwnCounter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OwnCounter](DndMcpAICsharpFun.Domain.OwnCounter.md)

#### Implements

[IEquatable<OwnCounter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_OwnCounter__ctor_System_String_System_String_System_Int32_DndMcpAICsharpFun_Domain_Entities_UsesBack_DndMcpAICsharpFun_Domain_Entities_UsesBack_System_Int32_"></a> OwnCounter\(string, string, int, UsesBack, UsesBack, int\)

A counter the player added, with its own rule of what each rest gives back.

```csharp
public OwnCounter(string Id, string Name, int Max, UsesBack ShortRest, UsesBack LongRest, int Used)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Max` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ShortRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

`LongRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

`Used` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_OwnCounter_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_OwnCounter_LongRest"></a> LongRest

```csharp
public UsesBack LongRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

### <a id="DndMcpAICsharpFun_Domain_OwnCounter_Max"></a> Max

```csharp
public int Max { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_OwnCounter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_OwnCounter_ShortRest"></a> ShortRest

```csharp
public UsesBack ShortRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

### <a id="DndMcpAICsharpFun_Domain_OwnCounter_Used"></a> Used

```csharp
public int Used { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

