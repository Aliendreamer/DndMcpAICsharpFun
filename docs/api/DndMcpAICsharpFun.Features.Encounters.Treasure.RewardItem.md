# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardItem"></a> Class RewardItem

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RewardItem : IEquatable<RewardItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardItem](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardItem.md)

#### Implements

[IEquatable<RewardItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardItem__ctor_System_String_System_Boolean_"></a> RewardItem\(string, bool\)

```csharp
public RewardItem(string Name, bool Known)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Known` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

It can be given as it is (`Item`); otherwise it is open ("+1 Weapon") or
a name neither our books nor the treasure tables have.

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardItem_Known"></a> Known

It can be given as it is (`Item`); otherwise it is open ("+1 Weapon") or
a name neither our books nor the treasure tables have.

```csharp
public bool Known { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardItem_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

