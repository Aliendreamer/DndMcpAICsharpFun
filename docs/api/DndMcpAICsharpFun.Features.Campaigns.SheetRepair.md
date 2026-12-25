# <a id="DndMcpAICsharpFun_Features_Campaigns_SheetRepair"></a> Class SheetRepair

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What a repaired hero went back to: the day of the older version, or null for an empty sheet.

```csharp
public sealed record SheetRepair : IEquatable<SheetRepair>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SheetRepair](DndMcpAICsharpFun.Features.Campaigns.SheetRepair.md)

#### Implements

[IEquatable<SheetRepair\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_SheetRepair__ctor_System_Nullable_System_DateTime__System_Int32_"></a> SheetRepair\(DateTime?, int\)

What a repaired hero went back to: the day of the older version, or null for an empty sheet.

```csharp
public SheetRepair(DateTime? From, int Level)
```

#### Parameters

`From` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_SheetRepair_From"></a> From

```csharp
public DateTime? From { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_SheetRepair_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

