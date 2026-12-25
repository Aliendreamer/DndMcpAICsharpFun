# <a id="DndMcpAICsharpFun_Features_Entities_FeatureUseColumns"></a> Class FeatureUseColumns

Namespace: [DndMcpAICsharpFun.Features.Entities](DndMcpAICsharpFun.Features.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Reading a use count from a column of a class's level table (shared by the loader's check and the projection).

```csharp
public static class FeatureUseColumns
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatureUseColumns](DndMcpAICsharpFun.Features.Entities.FeatureUseColumns.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Entities_FeatureUseColumns_Unlimited"></a> Unlimited

```csharp
public const int Unlimited = -1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_FeatureUseColumns_ClassName_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> ClassName\(EntityEnvelope\)

The subclass's class from its fields; null for any other entity.

```csharp
public static string? ClassName(EntityEnvelope entity)
```

#### Parameters

`entity` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Entities_FeatureUseColumns_ClassTable_DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> ClassTable\(CanonicalJsonFile, EntityEnvelope\)

The level table of the entity's class (its own, or a subclass's class); null when the file has none.

```csharp
public static CanonicalTable? ClassTable(CanonicalJsonFile file, EntityEnvelope entity)
```

#### Parameters

`file` [CanonicalJsonFile](DndMcpAICsharpFun.Domain.Entities.CanonicalJsonFile.md)

`entity` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)?

### <a id="DndMcpAICsharpFun_Features_Entities_FeatureUseColumns_TryByLevel_DndMcpAICsharpFun_Domain_Entities_CanonicalTable_System_String_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32___"></a> TryByLevel\(CanonicalTable, string, out IReadOnlyDictionary<int, int\>\)

The column as level reached to number, holding only the levels where the number changes. A blank, dash or
zero cell gives nothing: the feature isn't there yet. False when the column is missing or a cell is no number.

```csharp
public static bool TryByLevel(CanonicalTable table, string column, out IReadOnlyDictionary<int, int> byLevel)
```

#### Parameters

`table` [CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)

`column` [string](https://learn.microsoft.com/dotnet/api/system.string)

`byLevel` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

