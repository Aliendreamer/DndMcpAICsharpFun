# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView"></a> Class SessionView

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

A session as the pages show it. <code class="paramref">Number</code> is its place in the order of the start times.

```csharp
public sealed record SessionView : IEquatable<SessionView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)

#### Implements

[IEquatable<SessionView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView__ctor_System_Int64_System_Int32_System_String_System_DateTime_System_Nullable_System_DateTime__"></a> SessionView\(long, int, string, DateTime, DateTime?\)

A session as the pages show it. <code class="paramref">Number</code> is its place in the order of the start times.

```csharp
public SessionView(long Id, int Number, string Title, DateTime StartedAt, DateTime? EndedAt)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`StartedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`EndedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView_EndedAt"></a> EndedAt

```csharp
public DateTime? EndedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView_Number"></a> Number

```csharp
public int Number { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView_StartedAt"></a> StartedAt

```csharp
public DateTime StartedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionView_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

