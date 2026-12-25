# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_SubclassSpellsProjector"></a> Class SubclassSpellsProjector

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Projects each spellcasting subclass's 5etools additionalSpells into a
&lt;slug&gt;.table.&lt;subclass-slug&gt;-spells CanonicalTable (cols level|spells) for a projected book.

```csharp
public static class SubclassSpellsProjector
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SubclassSpellsProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.SubclassSpellsProjector.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_SubclassSpellsProjector_Project_System_String_System_String_"></a> Project\(string, string\)

```csharp
public static IReadOnlyList<CanonicalTable> Project(string fivetoolsDir, string sourceKey)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)\>

