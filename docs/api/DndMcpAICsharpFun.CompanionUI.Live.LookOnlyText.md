# <a id="DndMcpAICsharpFun_CompanionUI_Live_LookOnlyText"></a> Class LookOnlyText

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The text a page shows for a failed change: the look-only line while an admin is viewing, else the page's own text.

```csharp
public static class LookOnlyText
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LookOnlyText](DndMcpAICsharpFun.CompanionUI.Live.LookOnlyText.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LookOnlyText_For_System_Exception_System_String_"></a> For\(Exception, string\)

`Text` when <code class="paramref">ex</code> is a look-only refusal, also one wrapped by an
`InvalidOperationException` or `DbUpdateException`; otherwise <code class="paramref">fallback</code>.

```csharp
public static string For(Exception ex, string fallback)
```

#### Parameters

`ex` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

`fallback` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LookOnlyText_IsLookOnly_System_Exception_"></a> IsLookOnly\(Exception\)

True for a look-only refusal, also one wrapped by an `InvalidOperationException` or `DbUpdateException`.

```csharp
public static bool IsLookOnly(Exception ex)
```

#### Parameters

`ex` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

