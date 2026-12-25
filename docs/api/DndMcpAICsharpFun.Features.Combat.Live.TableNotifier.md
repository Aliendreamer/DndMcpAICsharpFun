# <a id="DndMcpAICsharpFun_Features_Combat_Live_TableNotifier"></a> Class TableNotifier

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Sends "the rows changed" to the table actors. A campaign without a table actor is left alone.

```csharp
public sealed class TableNotifier : ITableNotifier
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TableNotifier](DndMcpAICsharpFun.Features.Combat.Live.TableNotifier.md)

#### Implements

[ITableNotifier](DndMcpAICsharpFun.Features.Combat.Live.ITableNotifier.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_TableNotifier__ctor_Akka_Hosting_ActorRegistry_"></a> TableNotifier\(ActorRegistry\)

Sends "the rows changed" to the table actors. A campaign without a table actor is left alone.

```csharp
public TableNotifier(ActorRegistry registry)
```

#### Parameters

`registry` ActorRegistry

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_TableNotifier_CampaignRowsChanged_System_Int64_"></a> CampaignRowsChanged\(long\)

```csharp
public void CampaignRowsChanged(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

