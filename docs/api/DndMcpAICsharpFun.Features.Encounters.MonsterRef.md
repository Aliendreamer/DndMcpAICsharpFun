# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef"></a> Class MonsterRef

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A single monster's identity and XP contribution to an encounter, as evaluated by
`EncounterAssessor`.

```csharp
public sealed record MonsterRef : IEquatable<MonsterRef>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)

#### Implements

[IEquatable<MonsterRef\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef__ctor_System_String_System_String_System_Double_System_Int32_System_Int32_System_Int32_System_String_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__System_String_"></a> MonsterRef\(string, string, double, int, int, int, string?, int?, IReadOnlyList<string\>?, string?\)

A single monster's identity and XP contribution to an encounter, as evaluated by
`EncounterAssessor`.

```csharp
public MonsterRef(string Id, string Name, double Cr, int Xp, int InitiativeModifier = 0, int AverageHp = 0, string? HpFormula = null, int? Ac = null, IReadOnlyList<string>? Environments = null, string? CreatureType = null)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Xp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`InitiativeModifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AverageHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HpFormula` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Environments` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`CreatureType` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_Ac"></a> Ac

```csharp
[JsonIgnore]
public int? Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_AverageHp"></a> AverageHp

```csharp
public int AverageHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_Cr"></a> Cr

```csharp
public double Cr { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_CreatureType"></a> CreatureType

```csharp
[JsonIgnore]
public string? CreatureType { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_Environments"></a> Environments

```csharp
[JsonIgnore]
public IReadOnlyList<string>? Environments { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_HpFormula"></a> HpFormula

```csharp
public string? HpFormula { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_InitiativeModifier"></a> InitiativeModifier

```csharp
public int InitiativeModifier { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterRef_Xp"></a> Xp

```csharp
public int Xp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

