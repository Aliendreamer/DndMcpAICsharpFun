# <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoice"></a> Class SessionChoice

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What one form's "Session" select holds: until the user picks, it shows what the form would get by itself.

```csharp
public sealed class SessionChoice
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionChoice](DndMcpAICsharpFun.CompanionUI.Live.SessionChoice.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoice_Id"></a> Id

```csharp
public long? Id { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoice_Picked"></a> Picked

```csharp
public bool Picked { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoice_Pick_System_Nullable_System_Int64__"></a> Pick\(long?\)

```csharp
public void Pick(long? id)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoice_Reset"></a> Reset\(\)

```csharp
public void Reset()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_SessionChoice_Shown_System_Nullable_System_Int64__"></a> Shown\(long?\)

```csharp
public long? Shown(long? otherwise)
```

#### Parameters

`otherwise` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

