# <a id="DndMcpAICsharpFun_Features_Encounters_BudgetExample"></a> Class BudgetExample

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

"2 × CR 1/4": <code class="paramref">Count</code> monsters of this CR fit the band (after the 2014 group multiplier).

```csharp
public sealed record BudgetExample : IEquatable<BudgetExample>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BudgetExample](DndMcpAICsharpFun.Features.Encounters.BudgetExample.md)

#### Implements

[IEquatable<BudgetExample\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetExample__ctor_System_Int32_System_Double_"></a> BudgetExample\(int, double\)

"2 × CR 1/4": <code class="paramref">Count</code> monsters of this CR fit the band (after the 2014 group multiplier).

```csharp
public BudgetExample(int Count, double Cr)
```

#### Parameters

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetExample_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetExample_Cr"></a> Cr

```csharp
public double Cr { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetExample_Text"></a> Text

```csharp
public string Text { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

