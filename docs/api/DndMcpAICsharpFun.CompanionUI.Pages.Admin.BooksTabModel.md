# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_BooksTabModel"></a> Class BooksTabModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Admin](DndMcpAICsharpFun.CompanionUI.Pages.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

The decisions of the Books tab, kept out of the markup so they can be unit-tested.

```csharp
public static class BooksTabModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BooksTabModel](DndMcpAICsharpFun.CompanionUI.Pages.Admin.BooksTabModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_BooksTabModel_MaxPdfBytes"></a> MaxPdfBytes

The upload limit: the same 500 MB the host allows for the register route (Kestrel MaxRequestBodySize).

```csharp
public const long MaxPdfBytes = 524288000
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_BooksTabModel_ActionsFor_DndMcpAICsharpFun_Features_Admin_Books_BookRow_"></a> ActionsFor\(BookRow\)

The actions a row offers (Delete has its own button). A running row offers none.

```csharp
public static IReadOnlyList<BookAction> ActionsFor(BookRow row)
```

#### Parameters

`row` [BookRow](DndMcpAICsharpFun.Features.Admin.Books.BookRow.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookAction](DndMcpAICsharpFun.Domain.BookAction.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_BooksTabModel_DeleteConfirmMatches_System_String_System_String_"></a> DeleteConfirmMatches\(string?, string\)

The delete confirmation: the typed text, trimmed, must equal the display name exactly (case-sensitive).

```csharp
public static bool DeleteConfirmMatches(string? typed, string displayName)
```

#### Parameters

`typed` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_BooksTabModel_Label_DndMcpAICsharpFun_Domain_BookAction_"></a> Label\(BookAction\)

```csharp
public static string Label(BookAction action)
```

#### Parameters

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_BooksTabModel_RenderAllText_DndMcpAICsharpFun_Features_Admin_Books_RenderAllState_"></a> RenderAllText\(RenderAllState\)

The progress line of the server-held Render all run.

```csharp
public static string RenderAllText(RenderAllState s)
```

#### Parameters

`s` [RenderAllState](DndMcpAICsharpFun.Features.Admin.Books.RenderAllState.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_BooksTabModel_StateText_DndMcpAICsharpFun_Features_Admin_Books_BookRow_"></a> StateText\(BookRow\)

Live progress while a job runs, otherwise the last outcome, otherwise a dash.

```csharp
public static string StateText(BookRow row)
```

#### Parameters

`row` [BookRow](DndMcpAICsharpFun.Features.Admin.Books.BookRow.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

