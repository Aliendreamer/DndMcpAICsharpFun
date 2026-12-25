# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_OpenItem"></a> Class OpenItem

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

An item the books leave open, such as "+1 Weapon": the DM picks which one of <code class="paramref">Kind</code>.

```csharp
public sealed record OpenItem : IEquatable<OpenItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OpenItem](DndMcpAICsharpFun.Features.Encounters.Treasure.OpenItem.md)

#### Implements

[IEquatable<OpenItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_OpenItem__ctor_System_String_System_Int32_"></a> OpenItem\(string, int\)

An item the books leave open, such as "+1 Weapon": the DM picks which one of <code class="paramref">Kind</code>.

```csharp
public OpenItem(string Kind, int Bonus)
```

#### Parameters

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Bonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_OpenItem_Bonus"></a> Bonus

```csharp
public int Bonus { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_OpenItem_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

