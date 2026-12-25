# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildEdition"></a> Class BuildEdition

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

Maps a build's stored edition text to `DndVersion` in one place.

```csharp
public static class BuildEdition
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildEdition](DndMcpAICsharpFun.Features.PopularBuilds.BuildEdition.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildEdition_Text2014"></a> Text2014

```csharp
public const string Text2014 = "2014"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildEdition_Text2024"></a> Text2024

```csharp
public const string Text2024 = "2024"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildEdition_Matches_DndMcpAICsharpFun_Domain_PopularBuild_DndMcpAICsharpFun_Domain_DndVersion_"></a> Matches\(PopularBuild, DndVersion\)

```csharp
public static bool Matches(PopularBuild build, DndVersion edition)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildEdition_Text_DndMcpAICsharpFun_Domain_DndVersion_"></a> Text\(DndVersion\)

```csharp
public static string Text(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildEdition_TryParse_System_String_DndMcpAICsharpFun_Domain_DndVersion__"></a> TryParse\(string?, out DndVersion\)

```csharp
public static bool TryParse(string? text, out DndVersion edition)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

