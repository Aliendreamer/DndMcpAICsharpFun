# <a id="DndMcpAICsharpFun_Features_Downtime_DowntimeSources"></a> Class DowntimeSources

Namespace: [DndMcpAICsharpFun.Features.Downtime](DndMcpAICsharpFun.Features.Downtime.md)  
Assembly: DndMcpAICsharpFun.dll  

The source books downtime/crafting retrieval is scoped to. VALUES are the stable
`dnd_blocks.source_key` payloads (see <code>BookCatalog</code>), not display names — a mismatch scopes to
nothing. XGE holds the detailed downtime/crafting rules; the DMG holds the basics. Scoping to these
excludes unrelated prose a naive semantic query surfaces for a downtime question.

```csharp
public static class DowntimeSources
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DowntimeSources](DndMcpAICsharpFun.Features.Downtime.DowntimeSources.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Downtime_DowntimeSources_Keys"></a> Keys

```csharp
public static readonly IReadOnlyCollection<string> Keys
```

#### Field Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Downtime_DowntimeSources_TopK"></a> TopK

Higher than the default so an activity spanning cost + time surfaces each passage.

```csharp
public const int TopK = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

