# <a id="DndMcpAICsharpFun_Features_Combat_Live_IExpiring"></a> Interface IExpiring

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

A message that changes something. It carries the moment its sender gives up; once that has passed, the actors drop it
before deciding or writing anything (a change reported as failed must not land later). Null never expires. Reads and
the fight's own internal messages are not expiring.

```csharp
public interface IExpiring : ITableMessage
```

#### Implements

[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_IExpiring_Deadline"></a> Deadline

```csharp
DateTimeOffset? Deadline { get; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

