# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TextMatch"></a> Class TextMatch

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

C# twin of the Python extractor's match normaliser (<code>textnorm.py</code>) and token F1
(<code>boundary_score.py</code>). Keep the rules identical. Note: .NET <code>\s</code> / <code>\w</code> differ
slightly from Python's on exotic Unicode; irrelevant for the book text we handle.

```csharp
public static class TextMatch
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TextMatch](DndMcpAICsharpFun.Features.Ingestion.Programmatic.TextMatch.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TextMatch_FlattenText_System_Text_Json_Nodes_JsonNode_"></a> FlattenText\(JsonNode?\)

Every string leaf in document order, joined with single spaces.

```csharp
public static string FlattenText(JsonNode? v)
```

#### Parameters

`v` [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TextMatch_Matches_System_Text_Json_Nodes_JsonNode_System_Text_Json_Nodes_JsonNode_"></a> Matches\(JsonNode?, JsonNode?\)

```csharp
public static bool Matches(JsonNode? a, JsonNode? b)
```

#### Parameters

`a` [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)?

`b` [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TextMatch_Normalize_System_String_"></a> Normalize\(string\)

```csharp
public static string Normalize(string s)
```

#### Parameters

`s` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_TextMatch_TokenF1_System_String_System_String_"></a> TokenF1\(string, string\)

Token-multiset F1 over <code>\w+</code> lowercased tokens; 0 when either side is empty or disjoint.

```csharp
public static double TokenF1(string a, string b)
```

#### Parameters

`a` [string](https://learn.microsoft.com/dotnet/api/system.string)

`b` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

