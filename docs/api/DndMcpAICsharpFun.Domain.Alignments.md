# <a id="DndMcpAICsharpFun_Domain_Alignments"></a> Class Alignments

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

The nine character alignments (PHB 2014 ch. 4 / PHB 2024 ch. 2); a hero picks one when it is created.

```csharp
public static class Alignments
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Alignments](DndMcpAICsharpFun.Domain.Alignments.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Domain_Alignments_All"></a> All

```csharp
public static readonly IReadOnlyList<string> All
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Domain_Alignments_Normalize_System_String_"></a> Normalize\(string?\)

The canonical spelling of <code class="paramref">value</code>, or null when it is not one of the nine
("True Neutral" is accepted as Neutral).

```csharp
public static string? Normalize(string? value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

