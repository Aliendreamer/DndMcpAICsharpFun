# <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow"></a> Class MagicItemGuideRow

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

How many magic items a book suggests for a hero of these levels. No row-level security, like the packages.

```csharp
public sealed class MagicItemGuideRow
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicItemGuideRow](DndMcpAICsharpFun.Domain.MagicItemGuideRow.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_Campaign"></a> Campaign

Null: the book has one row for every campaign.

```csharp
public MagicCampaign? Campaign { get; set; }
```

#### Property Value

 [MagicCampaign](DndMcpAICsharpFun.Domain.Entities.MagicCampaign.md)?

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_Common"></a> Common

```csharp
public int Common { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_Edition"></a> Edition

```csharp
public string Edition { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_FromLevel"></a> FromLevel

```csharp
public int FromLevel { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_Rare"></a> Rare

```csharp
public int Rare { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_ToLevel"></a> ToLevel

```csharp
public int ToLevel { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_Uncommon"></a> Uncommon

```csharp
public int Uncommon { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_MagicItemGuideRow_VeryRare"></a> VeryRare

```csharp
public int VeryRare { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

