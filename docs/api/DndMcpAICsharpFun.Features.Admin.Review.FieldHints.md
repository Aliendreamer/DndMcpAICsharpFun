# <a id="DndMcpAICsharpFun_Features_Admin_Review_FieldHints"></a> Class FieldHints

Namespace: [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)  
Assembly: DndMcpAICsharpFun.dll  

Short hints for the review page: what shape a field takes (from the type's fields schema) and an example
value taken from an accepted entity of the same type.

```csharp
public static class FieldHints
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FieldHints](DndMcpAICsharpFun.Features.Admin.Review.FieldHints.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Review_FieldHints_Describe_System_Text_Json_JsonElement_"></a> Describe\(JsonElement\)

"integer", "array of string | object", "string, one of: a, b"… from one schema property.

```csharp
public static string Describe(JsonElement prop)
```

#### Parameters

`prop` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_FieldHints_Example_System_Text_Json_JsonElement_"></a> Example\(JsonElement\)

A compact example value, cut to a readable length.

```csharp
public static string Example(JsonElement value)
```

#### Parameters

`value` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

