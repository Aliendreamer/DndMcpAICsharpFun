# <a id="DndMcpAICsharpFun_Features_Live_InvitesChangedMessage"></a> Class InvitesChangedMessage

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record InvitesChangedMessage : LiveMessage, IEquatable<LiveMessage>, IEquatable<InvitesChangedMessage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveMessage](DndMcpAICsharpFun.Features.Live.LiveMessage.md) ← 
[InvitesChangedMessage](DndMcpAICsharpFun.Features.Live.InvitesChangedMessage.md)

#### Implements

[IEquatable<LiveMessage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<InvitesChangedMessage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_InvitesChangedMessage__ctor_System_Int64_"></a> InvitesChangedMessage\(long\)

```csharp
public InvitesChangedMessage(long UserId)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Features_Live_InvitesChangedMessage_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

