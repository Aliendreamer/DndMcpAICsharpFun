# <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsLimits"></a> Class ViewAsLimits

Namespace: [DndMcpAICsharpFun.Features.Auth.ViewAs](DndMcpAICsharpFun.Features.Auth.ViewAs.md)  
Assembly: DndMcpAICsharpFun.dll  

Constants of the look-only "view as user" feature.

```csharp
public static class ViewAsLimits
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewAsLimits](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsLimits.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsLimits_Limit"></a> Limit

How long one view may last. The SQL notice functions use the same 30 minutes (<code>ViewAsSessions</code> migration).

```csharp
public static readonly TimeSpan Limit
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

