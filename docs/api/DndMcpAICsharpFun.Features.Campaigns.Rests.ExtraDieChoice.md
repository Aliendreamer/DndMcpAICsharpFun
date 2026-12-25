# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ExtraDieChoice"></a> Class ExtraDieChoice

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

A die another feature of the party adds to a short rest.

```csharp
public sealed record ExtraDieChoice : IEquatable<ExtraDieChoice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExtraDieChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.ExtraDieChoice.md)

#### Implements

[IEquatable<ExtraDieChoice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ExtraDieChoice__ctor_System_String_System_Int32_"></a> ExtraDieChoice\(string, int\)

A die another feature of the party adds to a short rest.

```csharp
public ExtraDieChoice(string Name, int Size)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ExtraDieChoice_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_ExtraDieChoice_Size"></a> Size

```csharp
public int Size { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

