# <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_ObjectCanonicalTextRenderer"></a> Class ObjectCanonicalTextRenderer

Namespace: [DndMcpAICsharpFun.Features.Entities.CanonicalText](DndMcpAICsharpFun.Features.Entities.CanonicalText.md)  
Assembly: DndMcpAICsharpFun.dll  

Renders an `Object` entity (siege weapons, animated
objects, etc.) to canonical text: Armor Class, Hit Points, immunities/resistances, and attack
actions. A trimmed cousin of `MonsterCanonicalTextRenderer` — objects have no
ability scores, CR, speed, or legendary/lair actions.

```csharp
public sealed class ObjectCanonicalTextRenderer
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObjectCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.ObjectCanonicalTextRenderer.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_ObjectCanonicalTextRenderer_Render_System_String_DndMcpAICsharpFun_Domain_Entities_Fields_ObjectFields_"></a> Render\(string, ObjectFields\)

```csharp
public string Render(string name, ObjectFields f)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`f` [ObjectFields](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectFields.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

