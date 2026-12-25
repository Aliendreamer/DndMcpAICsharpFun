# <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Change"></a> Class Change

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Writes](DndMcpAICsharpFun.Features.Campaigns.Writes.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class Change
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Change](DndMcpAICsharpFun.Features.Campaigns.Writes.Change.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Change_Done__1___0_"></a> Done<T\>\(T\)

The change was made.

```csharp
public static Change<T> Done<T>(T value)
```

#### Parameters

`value` T

#### Returns

 [Change](DndMcpAICsharpFun.Features.Campaigns.Writes.Change\-1.md)<T\>

#### Type Parameters

`T` 

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Change_Nothing__1"></a> Nothing<T\>\(\)

Compared with what is stored, there is nothing to change.

```csharp
public static Change<T> Nothing<T>()
```

#### Returns

 [Change](DndMcpAICsharpFun.Features.Campaigns.Writes.Change\-1.md)<T\>

#### Type Parameters

`T` 

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Change_Rows__1_System_Int32___0_"></a> Rows<T\>\(int, T\)

The count an update or delete returned: 0 rows means the row was hidden, gone or not theirs.

```csharp
public static Change<T> Rows<T>(int count, T value)
```

#### Parameters

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`value` T

#### Returns

 [Change](DndMcpAICsharpFun.Features.Campaigns.Writes.Change\-1.md)<T\>

#### Type Parameters

`T` 

