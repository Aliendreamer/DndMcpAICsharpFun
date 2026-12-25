# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup"></a> Class NamedEntityLookup

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Finds the entities a question names: by the entity's own name ("Gloom Stalker") or by a feature inside its text
("Flurry of Blows" in the monk). Vector search misses these when the rest of the question reads like something
else; the found entities join the search's candidates. The books decide what is a name (a name, or a phrase
printed capitalised); the question and the names compare in one normal form (lower case, single spaces), so
"flurry of blows" and "Flurry of Blows" find the same. Built from the store on first use, rebuilt when stale.

```csharp
public sealed class NamedEntityLookup : IBookVersions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NamedEntityLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup.md)

#### Implements

[IBookVersions](DndMcpAICsharpFun.Features.Chat.IBookVersions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup__System_TimeProvider_"></a> NamedEntityLookup\(IServiceScopeFactory, ILogger<NamedEntityLookup\>, TimeProvider\)

```csharp
public NamedEntityLookup(IServiceScopeFactory scopes, ILogger<NamedEntityLookup> logger, TimeProvider time)
```

#### Parameters

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[NamedEntityLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Fields

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_MaxHolderChars"></a> MaxHolderChars

A whole entity text no longer than this may stand in for a prose excerpt cut from it.

```csharp
public const int MaxHolderChars = 4000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_ByNameAsync_System_String_System_Threading_CancellationToken_"></a> ByNameAsync\(string, CancellationToken\)

Every entry whose name is <code class="paramref">name</code> (in normal form), with its book: the same thing in each edition.

```csharp
public Task<IReadOnlyList<(string Id, string SourceBook)>> ByNameAsync(string name, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Id](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.id), [string](https://learn.microsoft.com/dotnet/api/system.string) [SourceBook](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.sourcebook)\)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_FindAsync_System_String_System_String_System_Threading_CancellationToken_System_Boolean_System_Boolean_"></a> FindAsync\(string, string?, CancellationToken, bool, bool\)

The ids the query names, with the length of the naming phrase; a whole-name match first. Without
<code class="paramref">mentions</code>, entries that only mention a phrase of the query are left out.

```csharp
public Task<IReadOnlyList<(string Id, int NameLength)>> FindAsync(string query, string? sourceBook, CancellationToken ct, bool oneWordHeadings = true, bool mentions = true)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`oneWordHeadings` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`mentions` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Id](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.id), [int](https://learn.microsoft.com/dotnet/api/system.int32) [NameLength](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.int32\-.namelength)\)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_FindMatchesAsync_System_String_System_String_System_Threading_CancellationToken_System_Boolean_"></a> FindMatchesAsync\(string, string?, CancellationToken, bool\)

Like `FindAsync`, with the phrase that the entry heads as a feature (`Heading`);
null for a name match or a mere mention.

```csharp
public Task<IReadOnlyList<NamedMatch>> FindMatchesAsync(string query, string? sourceBook, CancellationToken ct, bool oneWordHeadings = true)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`oneWordHeadings` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NamedMatch](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedMatch.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_HolderTextAsync_System_String_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> HolderTextAsync\(string, IReadOnlyCollection<string\>, CancellationToken\)

The text of the shortest entity of one of the books (up to `MaxHolderChars`) that holds the
opening of a prose excerpt, or null. Prose blocks lose tables (Travel Pace) that the entity text keeps.

```csharp
public Task<string?> HolderTextAsync(string excerpt, IReadOnlyCollection<string> sourceBooks, CancellationToken ct)
```

#### Parameters

`excerpt` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sourceBooks` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_Phrases_System_String_"></a> Phrases\(string\)

Every run of two to five words of the question, in normal form, longest first.

```csharp
public static IReadOnlyList<string> Phrases(string query)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_VersionsAsync_System_String_System_Threading_CancellationToken_"></a> VersionsAsync\(string, CancellationToken\)

The first named thing of the question (as the named-entity backstop reads it: rule and lore sections
dropped, the strongest name tier only) that two or more books print with texts that differ, one version
per book, first by rank; empty when there is none.

```csharp
public Task<IReadOnlyList<EntityVersion>> VersionsAsync(string question, CancellationToken ct)
```

#### Parameters

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityVersion](DndMcpAICsharpFun.Features.Chat.EntityVersion.md)\>\>

