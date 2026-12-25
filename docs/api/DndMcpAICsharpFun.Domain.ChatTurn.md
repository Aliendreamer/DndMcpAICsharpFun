# <a id="DndMcpAICsharpFun_Domain_ChatTurn"></a> Class ChatTurn

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class ChatTurn
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatTurn](DndMcpAICsharpFun.Domain.ChatTurn.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_CampaignId"></a> CampaignId

```csharp
public long? CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_Cards"></a> Cards

The ids of the entries an assistant answer shows as cards; null for user turns and turns saved before this existed.

```csharp
public List<string>? Cards { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_Content"></a> Content

```csharp
public string Content { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_HeroId"></a> HeroId

```csharp
public long? HeroId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_Role"></a> Role

```csharp
public string Role { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_Sources"></a> Sources

The book pages an assistant answer cites; null for user turns and turns saved before this existed.

```csharp
public List<ChatSource>? Sources { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)\>?

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_TraceId"></a> TraceId

The Langfuse trace id (32 hex) of the question an assistant answer replies to; null for user turns and untraced turns.

```csharp
public string? TraceId { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_ChatTurn_UserId"></a> UserId

```csharp
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

