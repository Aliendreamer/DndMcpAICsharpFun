# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightDeadline"></a> Class FightDeadline

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class FightDeadline
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightDeadline](DndMcpAICsharpFun.Features.Combat.Live.FightDeadline.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightDeadline_Passed_System_Object_System_TimeProvider_"></a> Passed\(object?, TimeProvider\)

True when the message has a deadline and it is not in the future.

```csharp
public static bool Passed(object? message, TimeProvider clock)
```

#### Parameters

`message` [object](https://learn.microsoft.com/dotnet/api/system.object)?

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

