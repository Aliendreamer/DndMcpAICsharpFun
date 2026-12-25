# <a id="DndMcpAICsharpFun_Domain_ProgressionStep"></a> Class ProgressionStep

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of a build's progression: at character <code class="paramref">Level</code> take <code class="paramref">Class</code> level <code class="paramref">ClassLevel</code>.

```csharp
public sealed record ProgressionStep : IEquatable<ProgressionStep>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)

#### Implements

[IEquatable<ProgressionStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_ProgressionStep__ctor_System_Int32_System_String_System_Int32_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> ProgressionStep\(int, string, int, string, IReadOnlyList<string\>?, IReadOnlyList<string\>?\)

One row of a build's progression: at character <code class="paramref">Level</code> take <code class="paramref">Class</code> level <code class="paramref">ClassLevel</code>.

```csharp
public ProgressionStep(int Level, string Class, int ClassLevel, string Gains, IReadOnlyList<string>? Subclasses = null, IReadOnlyList<string>? Feats = null)
```

#### Parameters

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Class` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ClassLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Gains` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Subclasses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Feats` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_ProgressionStep_Class"></a> Class

```csharp
public string Class { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ProgressionStep_ClassLevel"></a> ClassLevel

```csharp
public int ClassLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_ProgressionStep_Feats"></a> Feats

```csharp
public IReadOnlyList<string>? Feats { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_ProgressionStep_Gains"></a> Gains

```csharp
public string Gains { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ProgressionStep_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_ProgressionStep_Subclasses"></a> Subclasses

```csharp
public IReadOnlyList<string>? Subclasses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

