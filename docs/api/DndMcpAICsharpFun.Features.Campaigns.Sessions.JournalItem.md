# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalItem"></a> Class JournalItem

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of a session's journal. <code class="paramref">Id</code> is the id of the original (for an encounter, the campaign's
copy) and <code class="paramref">At</code> when it was made (for an encounter, when it was put into the session).

```csharp
public sealed record JournalItem : IEquatable<JournalItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[JournalItem](DndMcpAICsharpFun.Features.Campaigns.Sessions.JournalItem.md)

#### Implements

[IEquatable<JournalItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalItem__ctor_DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalKind_System_Int64_System_DateTime_System_String_System_String_"></a> JournalItem\(JournalKind, long, DateTime, string, string?\)

One row of a session's journal. <code class="paramref">Id</code> is the id of the original (for an encounter, the campaign's
copy) and <code class="paramref">At</code> when it was made (for an encounter, when it was put into the session).

```csharp
public JournalItem(JournalKind Kind, long Id, DateTime At, string Title, string? Detail)
```

#### Parameters

`Kind` [JournalKind](DndMcpAICsharpFun.Features.Campaigns.Sessions.JournalKind.md)

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`At` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Detail` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalItem_At"></a> At

```csharp
public DateTime At { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalItem_Detail"></a> Detail

```csharp
public string? Detail { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalItem_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalItem_Kind"></a> Kind

```csharp
public JournalKind Kind { get; init; }
```

#### Property Value

 [JournalKind](DndMcpAICsharpFun.Features.Campaigns.Sessions.JournalKind.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_JournalItem_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

