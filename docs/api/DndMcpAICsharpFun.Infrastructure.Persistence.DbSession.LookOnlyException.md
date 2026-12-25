# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyException"></a> Class LookOnlyException

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

A change was tried in a look-only (read-only) database session, such as an admin viewing as another user.

```csharp
public sealed class LookOnlyException : InvalidOperationException, ISerializable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[SystemException](https://learn.microsoft.com/dotnet/api/system.systemexception) ← 
[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) ← 
[LookOnlyException](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.LookOnlyException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

#### Inherited Members

[Exception.GetBaseException\(\)](https://learn.microsoft.com/dotnet/api/system.exception.getbaseexception), 
[Exception.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.exception.gettype), 
[Exception.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.exception.tostring), 
[Exception.Data](https://learn.microsoft.com/dotnet/api/system.exception.data), 
[Exception.HelpLink](https://learn.microsoft.com/dotnet/api/system.exception.helplink), 
[Exception.HResult](https://learn.microsoft.com/dotnet/api/system.exception.hresult), 
[Exception.InnerException](https://learn.microsoft.com/dotnet/api/system.exception.innerexception), 
[Exception.Message](https://learn.microsoft.com/dotnet/api/system.exception.message), 
[Exception.Source](https://learn.microsoft.com/dotnet/api/system.exception.source), 
[Exception.StackTrace](https://learn.microsoft.com/dotnet/api/system.exception.stacktrace), 
[Exception.TargetSite](https://learn.microsoft.com/dotnet/api/system.exception.targetsite), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyException__ctor_System_Exception_"></a> LookOnlyException\(Exception?\)

A change was tried in a look-only (read-only) database session, such as an admin viewing as another user.

```csharp
public LookOnlyException(Exception? inner)
```

#### Parameters

`inner` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)?

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyException__ctor"></a> LookOnlyException\(\)

```csharp
public LookOnlyException()
```

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyException_Text"></a> Text

```csharp
public const string Text = "Look only — you are viewing as another user."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

