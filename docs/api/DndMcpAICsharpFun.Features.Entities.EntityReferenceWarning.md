# <a id="DndMcpAICsharpFun_Features_Entities_EntityReferenceWarning"></a> Class EntityReferenceWarning

Namespace: [DndMcpAICsharpFun.Features.Entities](DndMcpAICsharpFun.Features.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EntityReferenceWarning : IEquatable<EntityReferenceWarning>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityReferenceWarning](DndMcpAICsharpFun.Features.Entities.EntityReferenceWarning.md)

#### Implements

[IEquatable<EntityReferenceWarning\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Entities_EntityReferenceWarning__ctor_System_String_System_String_System_String_"></a> EntityReferenceWarning\(string, string, string\)

```csharp
public EntityReferenceWarning(string SourceEntityId, string FieldPath, string MissingTargetId)
```

#### Parameters

`SourceEntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FieldPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`MissingTargetId` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Entities_EntityReferenceWarning_FieldPath"></a> FieldPath

```csharp
public string FieldPath { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Entities_EntityReferenceWarning_MissingTargetId"></a> MissingTargetId

```csharp
public string MissingTargetId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Entities_EntityReferenceWarning_SourceEntityId"></a> SourceEntityId

```csharp
public string SourceEntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

