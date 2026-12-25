# <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryCursor"></a> Class HistoryCursor

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Where the next page starts: after this session date and id in the newest-first order.

```csharp
public sealed record HistoryCursor : IEquatable<HistoryCursor>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HistoryCursor](DndMcpAICsharpFun.Features.Campaigns.HistoryCursor.md)

#### Implements

[IEquatable<HistoryCursor\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryCursor__ctor_System_DateOnly_System_Int64_"></a> HistoryCursor\(DateOnly, long\)

Where the next page starts: after this session date and id in the newest-first order.

```csharp
public HistoryCursor(DateOnly SessionDate, long Id)
```

#### Parameters

`SessionDate` [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly)

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryCursor_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryCursor_SessionDate"></a> SessionDate

```csharp
public DateOnly SessionDate { get; init; }
```

#### Property Value

 [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly)

