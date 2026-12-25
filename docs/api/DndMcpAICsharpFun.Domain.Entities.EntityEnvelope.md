# <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope"></a> Class EntityEnvelope

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EntityEnvelope : IEquatable<EntityEnvelope>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Implements

[IEquatable<EntityEnvelope\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_System_String_System_String_System_Nullable_System_Int32__DndMcpAICsharpFun_Domain_Entities_FirstAppearance_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_Revision__System_Collections_Generic_IReadOnlyList_System_String__System_String_System_Text_Json_JsonElement_System_String_System_String_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Domain_Entities_EntityDisposition_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityCheck__DndMcpAICsharpFun_Domain_Entities_EntityProvenance_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityNote__System_Collections_Generic_IReadOnlyList_System_String__"></a> EntityEnvelope\(string, EntityType, string, string, string, int?, FirstAppearance, IReadOnlyList<Revision\>, IReadOnlyList<string\>, string, JsonElement, string, string, bool, bool, bool, bool, IReadOnlyList<string\>, EntityDisposition, IReadOnlyList<EntityCheck\>, EntityProvenance?, IReadOnlyList<EntityNote\>?, IReadOnlyList<string\>?\)

```csharp
public EntityEnvelope(string Id, EntityType Type, string Name, string SourceBook, string Edition, int? Page, FirstAppearance FirstAppearedIn, IReadOnlyList<Revision> RevisedIn, IReadOnlyList<string> SettingTags, string CanonicalText, JsonElement Fields, string DataSource = "", string Authority = "", bool Srd = false, bool Srd52 = false, bool BasicRules2024 = false, bool NeedsReview = false, IReadOnlyList<string> Keywords = null, EntityDisposition Disposition = EntityDisposition.Accepted, IReadOnlyList<EntityCheck> Checks = null, EntityProvenance? Provenance = null, IReadOnlyList<EntityNote>? Notes = null, IReadOnlyList<string>? RelatedLore = null)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`FirstAppearedIn` [FirstAppearance](DndMcpAICsharpFun.Domain.Entities.FirstAppearance.md)

`RevisedIn` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Revision](DndMcpAICsharpFun.Domain.Entities.Revision.md)\>

`SettingTags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`CanonicalText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`DataSource` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Authority` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Srd` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Srd52` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`BasicRules2024` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`NeedsReview` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Keywords` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Disposition` [EntityDisposition](DndMcpAICsharpFun.Domain.Entities.EntityDisposition.md)

`Checks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityCheck](DndMcpAICsharpFun.Domain.Entities.EntityCheck.md)\>

`Provenance` [EntityProvenance](DndMcpAICsharpFun.Domain.Entities.EntityProvenance.md)?

`Notes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)\>?

`RelatedLore` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Authority"></a> Authority

```csharp
public string Authority { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_BasicRules2024"></a> BasicRules2024

```csharp
public bool BasicRules2024 { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_CanonicalText"></a> CanonicalText

```csharp
public string CanonicalText { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Checks"></a> Checks

```csharp
public IReadOnlyList<EntityCheck> Checks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityCheck](DndMcpAICsharpFun.Domain.Entities.EntityCheck.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_DataSource"></a> DataSource

```csharp
public string DataSource { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Disposition"></a> Disposition

```csharp
public EntityDisposition Disposition { get; init; }
```

#### Property Value

 [EntityDisposition](DndMcpAICsharpFun.Domain.Entities.EntityDisposition.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Edition"></a> Edition

```csharp
public string Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Fields"></a> Fields

```csharp
public JsonElement Fields { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_FirstAppearedIn"></a> FirstAppearedIn

```csharp
public FirstAppearance FirstAppearedIn { get; init; }
```

#### Property Value

 [FirstAppearance](DndMcpAICsharpFun.Domain.Entities.FirstAppearance.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Keywords"></a> Keywords

```csharp
public IReadOnlyList<string> Keywords { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_NeedsReview"></a> NeedsReview

```csharp
public bool NeedsReview { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Notes"></a> Notes

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<EntityNote>? Notes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Page"></a> Page

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Provenance"></a> Provenance

```csharp
public EntityProvenance? Provenance { get; init; }
```

#### Property Value

 [EntityProvenance](DndMcpAICsharpFun.Domain.Entities.EntityProvenance.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_RelatedLore"></a> RelatedLore

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<string>? RelatedLore { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_RevisedIn"></a> RevisedIn

```csharp
public IReadOnlyList<Revision> RevisedIn { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Revision](DndMcpAICsharpFun.Domain.Entities.Revision.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_SettingTags"></a> SettingTags

```csharp
public IReadOnlyList<string> SettingTags { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Srd"></a> Srd

```csharp
public bool Srd { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Srd52"></a> Srd52

```csharp
public bool Srd52 { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

