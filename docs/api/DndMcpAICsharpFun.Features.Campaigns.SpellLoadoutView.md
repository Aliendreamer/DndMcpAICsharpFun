# <a id="DndMcpAICsharpFun_Features_Campaigns_SpellLoadoutView"></a> Class SpellLoadoutView

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

One loadout as the panel shows it.

```csharp
public sealed record SpellLoadoutView : IEquatable<SpellLoadoutView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellLoadoutView](DndMcpAICsharpFun.Features.Campaigns.SpellLoadoutView.md)

#### Implements

[IEquatable<SpellLoadoutView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_SpellLoadoutView__ctor_System_Int64_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Boolean_"></a> SpellLoadoutView\(long, string, IReadOnlyList<string\>, bool\)

One loadout as the panel shows it.

```csharp
public SpellLoadoutView(long Id, string Name, IReadOnlyList<string> Spells, bool IsActive)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Spells` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`IsActive` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_SpellLoadoutView_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_SpellLoadoutView_IsActive"></a> IsActive

```csharp
public bool IsActive { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_SpellLoadoutView_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_SpellLoadoutView_Spells"></a> Spells

```csharp
public IReadOnlyList<string> Spells { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

