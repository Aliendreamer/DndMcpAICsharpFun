# <a id="DndMcpAICsharpFun_Features_Bastions_AttachableBastion"></a> Class AttachableBastion

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

A Bastion that could be attached to a campaign; `Reason` says why it cannot (null = it can).

```csharp
public sealed record AttachableBastion : IEquatable<AttachableBastion>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttachableBastion](DndMcpAICsharpFun.Features.Bastions.AttachableBastion.md)

#### Implements

[IEquatable<AttachableBastion\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_AttachableBastion__ctor_System_Int64_System_String_System_String_"></a> AttachableBastion\(long, string, string?\)

A Bastion that could be attached to a campaign; `Reason` says why it cannot (null = it can).

```csharp
public AttachableBastion(long Id, string Name, string? Reason)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_AttachableBastion_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Bastions_AttachableBastion_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_AttachableBastion_Reason"></a> Reason

```csharp
public string? Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

