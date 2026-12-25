# <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText"></a> Class MapLibraryText

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages](DndMcpAICsharpFun.CompanionUI.Pages.md)  
Assembly: DndMcpAICsharpFun.dll  

The words of the map library page, kept out of the markup.

```csharp
public static class MapLibraryText
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapLibraryText](DndMcpAICsharpFun.CompanionUI.Pages.MapLibraryText.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_ChangeRefusedText"></a> ChangeRefusedText

```csharp
public const string ChangeRefusedText = "That change wasn't saved. The map may be gone."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_DeleteConfirmText"></a> DeleteConfirmText

```csharp
public const string DeleteConfirmText = "Delete this map for good?"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_NoFileText"></a> NoFileText

```csharp
public const string NoFileText = "Choose a picture first."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_NoMapsText"></a> NoMapsText

```csharp
public const string NoMapsText = "No maps yet."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_NoMapsUploadText"></a> NoMapsUploadText

```csharp
public const string NoMapsUploadText = "No maps yet. Upload the first one."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_ReadFileFailedText"></a> ReadFileFailedText

```csharp
public const string ReadFileFailedText = "The file couldn't be read. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_UnusedText"></a> UnusedText

```csharp
public const string UnusedText = "Not in a campaign yet"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_UploadingText"></a> UploadingText

```csharp
public const string UploadingText = "Uploading…"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_DeleteQuestion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Maps_MapUse__"></a> DeleteQuestion\(IReadOnlyList<MapUse\>\)

The question before a deletion: a used map also leaves its campaigns.

```csharp
public static string DeleteQuestion(IReadOnlyList<MapUse> uses)
```

#### Parameters

`uses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MapUse](DndMcpAICsharpFun.Features.Maps.MapUse.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_NameFromFile_System_String_"></a> NameFromFile\(string\)

The file's name without its ending, as long as a map's name may be.

```csharp
public static string NameFromFile(string fileName)
```

#### Parameters

`fileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_MapLibraryText_UsedInText_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Maps_MapUse__"></a> UsedInText\(IReadOnlyList<MapUse\>\)

```csharp
public static string UsedInText(IReadOnlyList<MapUse> uses)
```

#### Parameters

`uses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MapUse](DndMcpAICsharpFun.Features.Maps.MapUse.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

