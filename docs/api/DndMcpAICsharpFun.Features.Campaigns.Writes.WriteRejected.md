# <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_WriteRejected"></a> Class WriteRejected

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Writes](DndMcpAICsharpFun.Features.Campaigns.Writes.md)  
Assembly: DndMcpAICsharpFun.dll  

For a write that has no answer of its own to a broken foreign key or uniqueness rule: it fails.

```csharp
public static class WriteRejected
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WriteRejected](DndMcpAICsharpFun.Features.Campaigns.Writes.WriteRejected.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_WriteRejected_By_System_String_"></a> By\(string?\)

```csharp
public static DbUpdateException By(string? constraint)
```

#### Parameters

`constraint` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [DbUpdateException](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbupdateexception)

