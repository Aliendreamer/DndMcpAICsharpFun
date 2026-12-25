# <a id="DndMcpAICsharpFun_CompanionUI_Live_TableMapRules"></a> Class TableMapRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The Game table's "new" mark on the Map tab.

```csharp
public static class TableMapRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TableMapRules](DndMcpAICsharpFun.CompanionUI.Live.TableMapRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_TableMapRules_Marks_System_Boolean_System_Nullable_System_Int64__System_Nullable_System_Int64__System_Boolean_"></a> Marks\(bool, long?, long?, bool\)

```csharp
public static bool Marks(bool marked, long? before, long? after, bool mapOpen)
```

#### Parameters

`marked` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`before` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

The map on the table before a live read, null for none.

`after` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

The map on the table after it.

`mapOpen` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

