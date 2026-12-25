# <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUse"></a> Class FeatureUse

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

A use with its entity resolved and <code>Column</code> already turned into <code>ByLevel</code> (unlimited = -1).
<code class="paramref">ClassName</code> is the subclass's class.

```csharp
public sealed record FeatureUse : IEquatable<FeatureUse>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)

#### Implements

[IEquatable<FeatureUse\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUse__ctor_DndMcpAICsharpFun_Domain_Entities_CanonicalFeatureUse_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_System_String_"></a> FeatureUse\(CanonicalFeatureUse, EntityType, string, string?\)

A use with its entity resolved and <code>Column</code> already turned into <code>ByLevel</code> (unlimited = -1).
<code class="paramref">ClassName</code> is the subclass's class.

```csharp
public FeatureUse(CanonicalFeatureUse Use, EntityType EntityType, string EntityName, string? ClassName)
```

#### Parameters

`Use` [CanonicalFeatureUse](DndMcpAICsharpFun.Domain.Entities.CanonicalFeatureUse.md)

`EntityType` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`EntityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ClassName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUse_ClassName"></a> ClassName

```csharp
public string? ClassName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUse_EntityName"></a> EntityName

```csharp
public string EntityName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUse_EntityType"></a> EntityType

```csharp
public EntityType EntityType { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUse_Use"></a> Use

```csharp
public CanonicalFeatureUse Use { get; init; }
```

#### Property Value

 [CanonicalFeatureUse](DndMcpAICsharpFun.Domain.Entities.CanonicalFeatureUse.md)

