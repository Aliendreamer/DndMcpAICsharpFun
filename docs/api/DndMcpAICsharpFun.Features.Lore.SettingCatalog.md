# <a id="DndMcpAICsharpFun_Features_Lore_SettingCatalog"></a> Class SettingCatalog

Namespace: [DndMcpAICsharpFun.Features.Lore](DndMcpAICsharpFun.Features.Lore.md)  
Assembly: DndMcpAICsharpFun.dll  

Maps a named campaign setting to the set of source books its lore lives in, always unioned with
the core rulebooks (generic rules apply in every world). The VALUES are stable `dnd_blocks.source_key`
payloads (see <code>BookCatalog</code>), not display names — a mismatch silently scopes to nothing. A
null/blank/unknown setting resolves to the EMPTY set, meaning "no source-book restriction" (unscoped,
today's behavior). In-code registry (like FivetoolsSourceRegistry); grows as setting books are ingested.

```csharp
public static class SettingCatalog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SettingCatalog](DndMcpAICsharpFun.Features.Lore.SettingCatalog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Lore_SettingCatalog_AllScopeKeys"></a> AllScopeKeys

Every key the setting-lore scope can ever resolve to: Core ∪ all per-setting book
keys. Used by startup health checks to enumerate every setting-scoped key, independent of
which setting a given campaign picks.

```csharp
public static IReadOnlySet<string> AllScopeKeys { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Lore_SettingCatalog_KnownSettings"></a> KnownSettings

```csharp
public static IReadOnlyList<string> KnownSettings { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Lore_SettingCatalog_Resolve_System_String_"></a> Resolve\(string?\)

```csharp
public static IReadOnlySet<string> Resolve(string? setting)
```

#### Parameters

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

