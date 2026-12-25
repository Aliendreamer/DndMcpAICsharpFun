# <a id="DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext"></a> Class CompanionToolContext

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

Who a tool works for and in which edition. `ExplicitEdition`: the caller (MCP) named the edition itself.
Never a tool parameter: the model must not be able to name another user.

```csharp
public sealed record CompanionToolContext : IEquatable<CompanionToolContext>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Implements

[IEquatable<CompanionToolContext\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext__ctor_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Boolean_"></a> CompanionToolContext\(long, DndVersion, bool\)

Who a tool works for and in which edition. `ExplicitEdition`: the caller (MCP) named the edition itself.
Never a tool parameter: the model must not be able to name another user.

```csharp
public CompanionToolContext(long UserId, DndVersion Edition, bool ExplicitEdition)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ExplicitEdition` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_ExplicitEdition"></a> ExplicitEdition

```csharp
public bool ExplicitEdition { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

