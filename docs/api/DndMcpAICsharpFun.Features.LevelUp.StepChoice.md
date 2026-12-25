# <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice"></a> Class StepChoice

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

One decision a level asks for. <code>Key</code> is the `Choices` key; the answer is the
chosen names joined by commas. FreeText means the UI also takes a typed pick.

```csharp
public sealed record StepChoice : IEquatable<StepChoice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StepChoice](DndMcpAICsharpFun.Features.LevelUp.StepChoice.md)

#### Implements

[IEquatable<StepChoice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice__ctor_System_String_DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoiceKind_System_String_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption__System_Boolean_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> StepChoice\(string, OpenChoiceKind, string, int, IReadOnlyList<CitedOption\>, bool, IReadOnlyList<string\>?, IReadOnlyList<string\>?\)

One decision a level asks for. <code>Key</code> is the `Choices` key; the answer is the
chosen names joined by commas. FreeText means the UI also takes a typed pick.

```csharp
public StepChoice(string Key, OpenChoiceKind Kind, string Label, int Count, IReadOnlyList<CitedOption> Options, bool FreeText, IReadOnlyList<string>? Taken = null, IReadOnlyList<string>? Boons = null)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Kind` [OpenChoiceKind](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoiceKind.md)

`Label` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

`FreeText` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Taken` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

Names the hero already has: the engine refuses them, and those among the options are shown
disabled.

`Boons` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

Which options are Epic Boons (their increase can pass 20); null where there are none.

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_Boons"></a> Boons

Which options are Epic Boons (their increase can pass 20); null where there are none.

```csharp
public IReadOnlyList<string>? Boons { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_FreeText"></a> FreeText

```csharp
public bool FreeText { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_Kind"></a> Kind

```csharp
public OpenChoiceKind Kind { get; init; }
```

#### Property Value

 [OpenChoiceKind](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoiceKind.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_Label"></a> Label

```csharp
public string Label { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_Options"></a> Options

```csharp
public IReadOnlyList<CitedOption> Options { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepChoice_Taken"></a> Taken

Names the hero already has: the engine refuses them, and those among the options are shown
disabled.

```csharp
public IReadOnlyList<string>? Taken { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

