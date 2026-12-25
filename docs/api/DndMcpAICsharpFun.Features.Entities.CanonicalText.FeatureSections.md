# <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_FeatureSections"></a> Class FeatureSections

Namespace: [DndMcpAICsharpFun.Features.Entities.CanonicalText](DndMcpAICsharpFun.Features.Entities.CanonicalText.md)  
Assembly: DndMcpAICsharpFun.dll  

Finds a class or subclass feature inside the long text of its entry, in every form the books print a feature
heading: its own line ("Flurry of Blows\nImmediately after…", 2014), a run-in heading ("Flurry of Blows. You can…",
2024), after a level ("Level 6: Aura of Protection\nYou radiate…"), or with the line break lost ("…modifier Flurry of
Blows Immediately…", as the store holds the 2014 monk). A mention in a sentence ("your Flurry of Blows, you can") and
a level-table row ("6th +3 Aura of Protection") are not headings.

```csharp
public static class FeatureSections
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatureSections](DndMcpAICsharpFun.Features.Entities.CanonicalText.FeatureSections.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_FeatureSections_Heads_System_String_System_String_"></a> Heads\(string, string\)

True when the text prints the feature as a heading (not a mere mention).

```csharp
public static bool Heads(string text, string name)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_FeatureSections_IsFeaturePhrase_System_String_"></a> IsFeaturePhrase\(string\)

False for a phrase that starts or ends on a small word ("flurry of", "of protection"): a fragment of a
feature name, not a name; it would match another feature ("Flurry of Healing and Harm").

```csharp
public static bool IsFeaturePhrase(string phrase)
```

#### Parameters

`phrase` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_FeatureSections_Section_System_String_System_String_System_Int32_"></a> Section\(string, string, int\)

The feature's section: its heading through the text before the next heading of any feature, at most
<code class="paramref">maxChars</code> characters (cut at a sentence end when there is one); null when the text does not head it.

```csharp
public static string? Section(string text, string name, int maxChars = 1500)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`maxChars` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

