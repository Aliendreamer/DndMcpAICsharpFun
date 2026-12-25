# <a id="DndMcpAICsharpFun_Domain_AttendanceState"></a> Enum AttendanceState

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A person's answer for one session. No row means "not answered yet".

```csharp
public enum AttendanceState
```

## Fields

`Joined = 0` 

`Left = 2` 

They joined a session of another campaign.



`NotToday = 1` 

The player said so.



`TakenOut = 3` 

The DM said so; only the DM puts them back.



