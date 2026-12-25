# <a id="DndMcpAICsharpFun_Features_Chat_Tools_CraftingTool"></a> Class CraftingTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CraftingTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CraftingTool](DndMcpAICsharpFun.Features.Chat.Tools.CraftingTool.md)

#### Implements

[ICompanionTool](DndMcpAICsharpFun.Features.Chat.Tools.ICompanionTool.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CraftingTool_Description"></a> Description

```csharp
public const string Description = "Calculate the EXACT time and cost to CRAFT an item. For a NONMAGICAL item pass its marketValue (gold) and optionally crafters; for a MAGIC item pass its rarity (common/uncommon/rare/very rare/legendary). Supply exactly ONE of marketValue or rarity. If you don't know the item's price or rarity, look it up with search_entities FIRST. Returns deterministic numbers (materials/gold cost, workweeks, days) and a rule citation — report these numbers and the citation EXACTLY as returned; never re-derive the arithmetic or invent numbers. Not tied to any campaign or character."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CraftingTool_Name"></a> Name

```csharp
public const string Name = "calculate_crafting"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CraftingTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_CraftingTool_Invoke_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_Nullable_System_Int32__System_String_System_Nullable_System_Int32__"></a> Invoke\(CompanionToolContext, int?, string?, int?\)

```csharp
public object Invoke(CompanionToolContext ctx, int? marketValue, string? rarity, int? crafters)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`marketValue` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`crafters` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

