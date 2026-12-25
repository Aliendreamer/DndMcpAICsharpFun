# <a id="DndMcpAICsharpFun_CompanionUI_Live_ScratchTabMemory"></a> Class ScratchTabMemory

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the Encounter builder keeps for the circuit, so leaving the page and coming back shows the same.
Nothing is stored in the database.

```csharp
public sealed class ScratchTabMemory
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ScratchTabMemory](DndMcpAICsharpFun.CompanionUI.Live.ScratchTabMemory.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_ScratchTabMemory_Tab"></a> Tab

The page tab last open (Build or My encounters), kept for the circuit.

```csharp
public ScratchTab Tab { get; set; }
```

#### Property Value

 [ScratchTab](DndMcpAICsharpFun.CompanionUI.Live.ScratchTab.md)

