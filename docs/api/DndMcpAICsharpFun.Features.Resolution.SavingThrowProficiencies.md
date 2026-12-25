# <a id="DndMcpAICsharpFun_Features_Resolution_SavingThrowProficiencies"></a> Class SavingThrowProficiencies

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

PHB proficient saving-throw abilities per class. A character is proficient in exactly these two
saves, granted by the STARTING class only (5e grants no save proficiency from multiclassing).

```csharp
public static class SavingThrowProficiencies
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SavingThrowProficiencies](DndMcpAICsharpFun.Features.Resolution.SavingThrowProficiencies.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_SavingThrowProficiencies_For_System_String_"></a> For\(string\)

The two proficient save abilities for a class, or null for an unknown/homebrew class.

```csharp
public static (string, string)? For(string @class)
```

#### Parameters

`class` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 \([string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\)?

