# <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock"></a> Class NpcStatBlock

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

A grounded NPC stat block resolved from a real corpus Monster entity.

```csharp
public sealed record NpcStatBlock : IEquatable<NpcStatBlock>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcStatBlock](DndMcpAICsharpFun.Features.Npc.NpcStatBlock.md)

#### Implements

[IEquatable<NpcStatBlock\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock__ctor_System_String_System_String_System_Nullable_System_Double__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_"></a> NpcStatBlock\(string, string, double?, int?, int?, int?, int?, int?, int?, int?, string\)

A grounded NPC stat block resolved from a real corpus Monster entity.

```csharp
public NpcStatBlock(string Name, string SourceBook, double? Cr, int? Hp, int? Str, int? Dex, int? Con, int? Int, int? Wis, int? Cha, string CanonicalText)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Cr` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`Hp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Str` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Dex` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Con` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Int` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Wis` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Cha` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CanonicalText` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_CanonicalText"></a> CanonicalText

```csharp
public string CanonicalText { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Cha"></a> Cha

```csharp
public int? Cha { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Con"></a> Con

```csharp
public int? Con { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Cr"></a> Cr

```csharp
public double? Cr { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Dex"></a> Dex

```csharp
public int? Dex { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Hp"></a> Hp

```csharp
public int? Hp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Int"></a> Int

```csharp
public int? Int { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Str"></a> Str

```csharp
public int? Str { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Npc_NpcStatBlock_Wis"></a> Wis

```csharp
public int? Wis { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

