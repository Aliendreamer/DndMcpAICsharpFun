# <a id="DndMcpAICsharpFun_Domain_BastionLayout"></a> Class BastionLayout

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BastionLayout
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionLayout](DndMcpAICsharpFun.Domain.BastionLayout.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_BastionLayout_Basic"></a> Basic

```csharp
public List<BasicPick> Basic { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BasicPick](DndMcpAICsharpFun.Domain.BasicPick.md)\>

### <a id="DndMcpAICsharpFun_Domain_BastionLayout_Pending"></a> Pending

Multi-turn work whose product reaches the Stores on `ReadyDay`.

```csharp
public List<PendingWork> Pending { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[PendingWork](DndMcpAICsharpFun.Domain.PendingWork.md)\>

### <a id="DndMcpAICsharpFun_Domain_BastionLayout_Special"></a> Special

```csharp
public List<SpecialPick> Special { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[SpecialPick](DndMcpAICsharpFun.Domain.SpecialPick.md)\>

