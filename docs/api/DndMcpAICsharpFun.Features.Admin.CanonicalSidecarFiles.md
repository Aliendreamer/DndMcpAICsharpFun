# <a id="DndMcpAICsharpFun_Features_Admin_CanonicalSidecarFiles"></a> Class CanonicalSidecarFiles

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Sidecar JSON files written alongside a book's canonical <code>&lt;slug&gt;.json</code>
(errors / warnings / declined records and run checkpoints). They are NOT
`CanonicalJsonFile` documents, so any
enumeration of canonical files for validation or normalization MUST skip them — otherwise
the loader fails trying to parse a sidecar (e.g. <code>&lt;slug&gt;.declined.json</code>) as a
canonical file.

```csharp
public static class CanonicalSidecarFiles
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalSidecarFiles](DndMcpAICsharpFun.Features.Admin.CanonicalSidecarFiles.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalSidecarFiles_IsSidecar_System_String_"></a> IsSidecar\(string\)

True if <code class="paramref">path</code> is a sidecar file, not a canonical entity file.

```csharp
public static bool IsSidecar(string path)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalSidecarFiles_ReplaceableSidecarPaths_System_String_System_String_"></a> ReplaceableSidecarPaths\(string, string\)

Paths of the LLM-pipeline sidecars for <code class="paramref">slug</code> that exist in <code class="paramref">dir</code>.

```csharp
public static IEnumerable<string> ReplaceableSidecarPaths(string dir, string slug)
```

#### Parameters

`dir` [string](https://learn.microsoft.com/dotnet/api/system.string)

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

