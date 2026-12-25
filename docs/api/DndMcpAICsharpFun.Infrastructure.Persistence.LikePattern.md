# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_LikePattern"></a> Class LikePattern

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence](DndMcpAICsharpFun.Infrastructure.Persistence.md)  
Assembly: DndMcpAICsharpFun.dll  

Builds <code>ILIKE</code> patterns from user-typed text, so a typed <code>%</code> or <code>_</code> matches itself.

```csharp
public static class LikePattern
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LikePattern](DndMcpAICsharpFun.Infrastructure.Persistence.LikePattern.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_LikePattern_Escape"></a> Escape

The escape character to pass as the third argument of <code>EF.Functions.ILike</code>.

```csharp
public const string Escape = "\\"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_LikePattern_Contains_System_String_"></a> Contains\(string\)

A "contains" pattern for <code class="paramref">text</code> (already trimmed and non-empty).

```csharp
public static string Contains(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

