# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroImport"></a> Class HeroImport

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What a hero file held: the checked values, or the one plain message why it was refused.
`State` is null for a file without one: the hero starts with the sheet's hit points and nothing spent.

```csharp
public sealed record HeroImport : IEquatable<HeroImport>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroImport](DndMcpAICsharpFun.Features.Campaigns.HeroImport.md)

#### Implements

[IEquatable<HeroImport\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroImport__ctor_System_String_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_DndMcpAICsharpFun_Domain_HeroState_"></a> HeroImport\(string?, DndVersion, CharacterSheet?, string?, HeroState?\)

What a hero file held: the checked values, or the one plain message why it was refused.
`State` is null for a file without one: the hero starts with the sheet's hit points and nothing spent.

```csharp
public HeroImport(string? Name, DndVersion Edition, CharacterSheet? Sheet, string? Error, HeroState? State = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`State` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroImport_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroImport_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroImport_Name"></a> Name

```csharp
public string? Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroImport_Sheet"></a> Sheet

```csharp
public CharacterSheet? Sheet { get; init; }
```

#### Property Value

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroImport_State"></a> State

```csharp
public HeroState? State { get; init; }
```

#### Property Value

 [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)?

