# <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry"></a> Class CampaignLogEntry

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CampaignLogEntry
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_ForHeroId"></a> ForHeroId

Of a hidden entry: the hero whose owner may read it too; null for an entry hidden from all but the DMs.

```csharp
public long? ForHeroId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_Hidden"></a> Hidden

```csharp
public bool Hidden { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_Kind"></a> Kind

```csharp
public CampaignLogKind Kind { get; set; }
```

#### Property Value

 [CampaignLogKind](DndMcpAICsharpFun.Domain.CampaignLogKind.md)

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_Label"></a> Label

```csharp
public string? Label { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_PayloadJson"></a> PayloadJson

```csharp
public string PayloadJson { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_SessionId"></a> SessionId

The session it was written in; null for none.

```csharp
public long? SessionId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_CampaignLogEntry_UserId"></a> UserId

```csharp
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

