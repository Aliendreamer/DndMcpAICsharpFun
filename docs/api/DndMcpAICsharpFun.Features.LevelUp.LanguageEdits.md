# <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageEdits"></a> Class LanguageEdits

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The rule for hand-edited languages: a language that is new compared with the saved sheet must be one of the
edition's book languages. Values the saved sheet already holds (an old free-text entry) stay allowed.

```csharp
public static class LanguageEdits
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LanguageEdits](DndMcpAICsharpFun.Features.LevelUp.LanguageEdits.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageEdits_FirstRefused_DndMcpAICsharpFun_Features_LevelUp_ILanguageCatalog_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IEnumerable_System_String__System_Collections_Generic_IEnumerable_System_String__"></a> FirstRefused\(ILanguageCatalog, DndVersion, IEnumerable<string\>?, IEnumerable<string\>\)

The first newly added language that is not on the edition's list, or null when every addition is allowed.

```csharp
public static string? FirstRefused(ILanguageCatalog catalog, DndVersion edition, IEnumerable<string>? saved, IEnumerable<string> edited)
```

#### Parameters

`catalog` [ILanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.ILanguageCatalog.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`saved` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`edited` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

