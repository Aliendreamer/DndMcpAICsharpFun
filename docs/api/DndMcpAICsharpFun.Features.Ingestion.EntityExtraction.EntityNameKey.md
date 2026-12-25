# <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntityNameKey"></a> Class EntityNameKey

Namespace: [DndMcpAICsharpFun.Features.Ingestion.EntityExtraction](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.md)  
Assembly: DndMcpAICsharpFun.dll  

The key under which two spellings of one name are the same entry.

```csharp
public static class EntityNameKey
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityNameKey](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityNameKey.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntityNameKey_Normalize_System_String_"></a> Normalize\(string\)

Lower case, letters and digits only: "Mage Armor" and "MAGEARMOR" give the same key.

```csharp
public static string Normalize(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

