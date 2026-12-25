# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsBookInfo"></a> Class FivetoolsBookInfo

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record FivetoolsBookInfo : IEquatable<FivetoolsBookInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsBookInfo](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsBookInfo.md)

#### Implements

[IEquatable<FivetoolsBookInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsBookInfo__ctor_System_String_System_String_System_String_System_Int32_System_String_"></a> FivetoolsBookInfo\(string, string, string, int, string\)

```csharp
public FivetoolsBookInfo(string SourceKey, string Name, string Group, int PublishedYear, string DisplayAbbr)
```

#### Parameters

`SourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Group` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PublishedYear` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DisplayAbbr` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsBookInfo_DisplayAbbr"></a> DisplayAbbr

```csharp
public string DisplayAbbr { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsBookInfo_Group"></a> Group

```csharp
public string Group { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsBookInfo_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsBookInfo_PublishedYear"></a> PublishedYear

```csharp
public int PublishedYear { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsBookInfo_SourceKey"></a> SourceKey

```csharp
public string SourceKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

