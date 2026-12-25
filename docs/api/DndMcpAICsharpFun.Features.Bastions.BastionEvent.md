# <a id="DndMcpAICsharpFun_Features_Bastions_BastionEvent"></a> Class BastionEvent

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of the Bastion Events table: rolls <code>From</code> to <code>To</code> (d100).

```csharp
public sealed record BastionEvent : IEquatable<BastionEvent>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionEvent](DndMcpAICsharpFun.Features.Bastions.BastionEvent.md)

#### Implements

[IEquatable<BastionEvent\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEvent__ctor_System_Int32_System_Int32_System_String_System_String_"></a> BastionEvent\(int, int, string, string\)

One row of the Bastion Events table: rolls <code>From</code> to <code>To</code> (d100).

```csharp
public BastionEvent(int From, int To, string Name, string Text)
```

#### Parameters

`From` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`To` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEvent_From"></a> From

```csharp
public int From { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEvent_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEvent_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEvent_To"></a> To

```csharp
public int To { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

