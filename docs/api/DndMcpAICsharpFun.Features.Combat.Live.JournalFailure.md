# <a id="DndMcpAICsharpFun_Features_Combat_Live_JournalFailure"></a> Class JournalFailure

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Tells the two ways a fight's journal can fail to recover apart. Stored data that cannot be deserialized (an unknown
event version, a broken payload) will never read, so the fight starts again from its rows. Anything else (a dropped
connection, a timeout, an open circuit breaker) says nothing about the data: the journal stays as it is.

```csharp
public static class JournalFailure
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[JournalFailure](DndMcpAICsharpFun.Features.Combat.Live.JournalFailure.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_JournalFailure_IsUnreadableData_System_Exception_"></a> IsUnreadableData\(Exception?\)

True when the failure, or anything it wraps, is a serialization or JSON error.

```csharp
public static bool IsUnreadableData(Exception? failure)
```

#### Parameters

`failure` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

