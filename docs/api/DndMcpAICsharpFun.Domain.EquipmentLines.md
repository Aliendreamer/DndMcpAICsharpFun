# <a id="DndMcpAICsharpFun_Domain_EquipmentLines"></a> Class EquipmentLines

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class EquipmentLines
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EquipmentLines](DndMcpAICsharpFun.Domain.EquipmentLines.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Domain_EquipmentLines_Add_System_Collections_Generic_List_DndMcpAICsharpFun_Domain_EquipmentLine__System_String_System_Int32_System_Boolean_"></a> Add\(List<EquipmentLine\>, string, int, bool\)

Raises the first carried line of that name without an own weight, else adds one. A line never holds more
than `MaxQuantity`. A secret item never joins an open line, nor an open one a secret line.

```csharp
public static void Add(List<EquipmentLine> lines, string name, int quantity = 1, bool secret = false)
```

#### Parameters

`lines` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)\>

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`quantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`secret` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

