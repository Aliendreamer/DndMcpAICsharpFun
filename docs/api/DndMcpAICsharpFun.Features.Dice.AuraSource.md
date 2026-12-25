# <a id="DndMcpAICsharpFun_Features_Dice_AuraSource"></a> Class AuraSource

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

A paladin whose Aura of Protection covers a hero: the paladin's name and Charisma modifier. A null
<code class="paramref">ChaMod</code> means the paladin's sheet could not be read.

```csharp
public sealed record AuraSource : IEquatable<AuraSource>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AuraSource](DndMcpAICsharpFun.Features.Dice.AuraSource.md)

#### Implements

[IEquatable<AuraSource\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_AuraSource__ctor_System_String_System_Nullable_System_Int32__"></a> AuraSource\(string, int?\)

A paladin whose Aura of Protection covers a hero: the paladin's name and Charisma modifier. A null
<code class="paramref">ChaMod</code> means the paladin's sheet could not be read.

```csharp
public AuraSource(string PaladinName, int? ChaMod)
```

#### Parameters

`PaladinName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ChaMod` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_AuraSource_ChaMod"></a> ChaMod

```csharp
public int? ChaMod { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Dice_AuraSource_PaladinName"></a> PaladinName

```csharp
public string PaladinName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

