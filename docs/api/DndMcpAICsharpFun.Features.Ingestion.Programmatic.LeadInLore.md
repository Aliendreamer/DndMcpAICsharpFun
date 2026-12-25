# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LeadInLore"></a> Class LeadInLore

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

A Lore entity whose whole text is one sentence that only introduces what follows ("Here are sample adventure
hooks…", "The spells are presented in alphabetical order.") or a back-cover blurb. It carries no content of its own,
so its disposition is `Declined` (openspec lead-in-lore-declined).

```csharp
public static class LeadInLore
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LeadInLore](DndMcpAICsharpFun.Features.Ingestion.Programmatic.LeadInLore.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LeadInLore_WaiverName"></a> WaiverName

The name an approval lists in <code>WaivedChecks</code> to overrule this rule. Not a real check name.

```csharp
public const string WaiverName = "lead-in"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LeadInLore_Is_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> Is\(EntityEnvelope\)

```csharp
public static bool Is(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

