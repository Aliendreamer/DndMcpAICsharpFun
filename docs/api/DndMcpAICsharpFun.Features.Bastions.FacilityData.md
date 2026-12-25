# <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData"></a> Class FacilityData

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

A Bastion facility from the book (the 2024 DMG), read from its entity.

```csharp
public sealed record FacilityData : IEquatable<FacilityData>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)

#### Implements

[IEquatable<FacilityData\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData__ctor_System_String_DndMcpAICsharpFun_Features_Bastions_FacilityType_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_Prerequisite__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FacilitySpace__System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_BastionOrder__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_OrderOption__System_String_System_String_System_Int32_System_Boolean_"></a> FacilityData\(string, FacilityType, int, IReadOnlyList<Prerequisite\>, IReadOnlyList<FacilitySpace\>, int, IReadOnlyList<BastionOrder\>, IReadOnlyList<OrderOption\>, string, string, int, bool\)

A Bastion facility from the book (the 2024 DMG), read from its entity.

```csharp
public FacilityData(string Name, FacilityType Type, int Level, IReadOnlyList<Prerequisite> Prerequisites, IReadOnlyList<FacilitySpace> Spaces, int Hirelings, IReadOnlyList<BastionOrder> Orders, IReadOnlyList<OrderOption> Options, string Text, string Source, int Page, bool AllowMultiple = false)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [FacilityType](DndMcpAICsharpFun.Features.Bastions.FacilityType.md)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Prerequisites` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Prerequisite](DndMcpAICsharpFun.Features.Bastions.Prerequisite.md)\>

`Spaces` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)\>

`Hirelings` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Orders` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)\>

`Options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OrderOption](DndMcpAICsharpFun.Features.Bastions.OrderOption.md)\>

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AllowMultiple` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_AllowMultiple"></a> AllowMultiple

```csharp
public bool AllowMultiple { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Hirelings"></a> Hirelings

```csharp
public int Hirelings { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Options"></a> Options

```csharp
public IReadOnlyList<OrderOption> Options { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OrderOption](DndMcpAICsharpFun.Features.Bastions.OrderOption.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Orders"></a> Orders

```csharp
public IReadOnlyList<BastionOrder> Orders { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Page"></a> Page

```csharp
public int Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Prerequisites"></a> Prerequisites

```csharp
public IReadOnlyList<Prerequisite> Prerequisites { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Prerequisite](DndMcpAICsharpFun.Features.Bastions.Prerequisite.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Spaces"></a> Spaces

```csharp
public IReadOnlyList<FacilitySpace> Spaces { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityData_Type"></a> Type

```csharp
public FacilityType Type { get; init; }
```

#### Property Value

 [FacilityType](DndMcpAICsharpFun.Features.Bastions.FacilityType.md)

