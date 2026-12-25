# <a id="DndMcpAICsharpFun_Features_Encounters_CrStatistics"></a> Class CrStatistics

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The 2014 DMG "Monster Statistics by Challenge Rating" table (DMG p. 274): the armor class, hit points, attack bonus and
damage per round a monster of that CR is expected to have. It is the fallback when a stat block's attacks cannot be
read, and the estimate marks every monster that used it. Hit points and damage are the middle of the printed range.

```csharp
public static class CrStatistics
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CrStatistics](DndMcpAICsharpFun.Features.Encounters.CrStatistics.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_CrStatistics_For_System_Double_"></a> For\(double\)

The row of the highest listed CR that is not above <code class="paramref">cr</code> (the first row below 0, the last above 30).

```csharp
public static CrRow For(double cr)
```

#### Parameters

`cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [CrRow](DndMcpAICsharpFun.Features.Encounters.CrRow.md)

