# <a id="DndMcpAICsharpFun_Domain_ChoiceSetRow"></a> Class ChoiceSetRow

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A "choose one from a list" set (e.g. tool proficiency options, background feature choices).
OptionsJson holds the option strings as a JSON array.

```csharp
public sealed class ChoiceSetRow
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChoiceSetRow](DndMcpAICsharpFun.Domain.ChoiceSetRow.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_ChoiceSetRow_CanonicalId"></a> CanonicalId

```csharp
public string CanonicalId { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ChoiceSetRow_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_ChoiceSetRow_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ChoiceSetRow_OptionsJson"></a> OptionsJson

JSON array of option strings.

```csharp
public string OptionsJson { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

