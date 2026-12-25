# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_CounterBack"></a> Class CounterBack

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

Uses a rest gives back to one counter.

```csharp
public sealed record CounterBack : IEquatable<CounterBack>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CounterBack](DndMcpAICsharpFun.Features.Campaigns.Rests.CounterBack.md)

#### Implements

[IEquatable<CounterBack\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_CounterBack__ctor_System_String_System_String_System_Int32_"></a> CounterBack\(string, string, int\)

Uses a rest gives back to one counter.

```csharp
public CounterBack(string Key, string Name, int Back)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Back` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_CounterBack_Back"></a> Back

```csharp
public int Back { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_CounterBack_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_CounterBack_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

