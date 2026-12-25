# <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_SecretItems"></a> Class SecretItems

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Gifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.md)  
Assembly: DndMcpAICsharpFun.dll  

A sheet as someone may see it. Pure.

```csharp
public static class SecretItems
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SecretItems](DndMcpAICsharpFun.Features.Campaigns.Gifts.SecretItems.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_SecretItems_For_DndMcpAICsharpFun_Domain_CharacterSheet_System_Boolean_"></a> For\(CharacterSheet, bool\)

The sheet itself for who sees secrets, and for one without any. Else a copy without the secret lines, without their
names in the attuned items and the worn armour, and without the "how it is worked out" texts that name them; a name an
open line has too stays. The copy is marked `Filtered` and is never saved. Numbers that
follow from an item (armour class, a bonus) stay.

```csharp
public static CharacterSheet For(CharacterSheet sheet, bool seesSecrets)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`seesSecrets` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

