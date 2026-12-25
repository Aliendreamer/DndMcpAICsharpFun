# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice"></a> Class SlotChoice

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

Slots that can be chosen: together at most `Levels` levels, none above `UpTo`.

```csharp
public sealed record SlotChoice : IEquatable<SlotChoice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)

#### Implements

[IEquatable<SlotChoice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice__ctor_System_String_System_String_System_Int32_System_Int32_"></a> SlotChoice\(string, string, int, int\)

Slots that can be chosen: together at most `Levels` levels, none above `UpTo`.

```csharp
public SlotChoice(string Key, string Name, int Levels, int UpTo)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Levels` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`UpTo` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_Levels"></a> Levels

```csharp
public int Levels { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_UpTo"></a> UpTo

```csharp
public int UpTo { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

