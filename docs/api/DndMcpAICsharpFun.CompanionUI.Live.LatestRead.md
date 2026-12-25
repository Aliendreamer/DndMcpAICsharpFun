# <a id="DndMcpAICsharpFun_CompanionUI_Live_LatestRead"></a> Class LatestRead

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Keeps an older read from overwriting a newer one. Take a ticket before reading and ask `Accept` after: a
read that started later wins, however the two finish. `Supersede` is for a change the page itself just
saved: every read that started before it is stale. Used on a page's single dispatcher, so no lock is needed.

```csharp
public sealed class LatestRead
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LatestRead](DndMcpAICsharpFun.CompanionUI.Live.LatestRead.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LatestRead_Accept_System_Int64_"></a> Accept\(long\)

```csharp
public bool Accept(long ticket)
```

#### Parameters

`ticket` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LatestRead_Begin"></a> Begin\(\)

```csharp
public long Begin()
```

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LatestRead_Supersede"></a> Supersede\(\)

```csharp
public void Supersede()
```

