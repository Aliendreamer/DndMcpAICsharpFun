# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_DraconicAncestryResolutionProjector"></a> Class DraconicAncestryResolutionProjector

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Emits the RESOLUTION-shaped Draconic Ancestry artifacts that drive CharacterResolutionService
breath-weapon resolution for PHB: a normalized table (ancestry/damageType/breathArea/saveAbility),
a companion choiceset, and the breath-damage-by-tier table. Distinct from the generic captioned
projection, which cedes the phb14.table.draconic-ancestry id to this.

```csharp
public static class DraconicAncestryResolutionProjector
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DraconicAncestryResolutionProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.DraconicAncestryResolutionProjector.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_DraconicAncestryResolutionProjector_Project_System_String_System_String_"></a> Project\(string, string\)

```csharp
public static ResolutionArtifacts Project(string fivetoolsDir, string sourceKey)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [ResolutionArtifacts](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ResolutionArtifacts.md)

