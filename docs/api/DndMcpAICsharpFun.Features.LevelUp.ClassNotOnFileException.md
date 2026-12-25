# <a id="DndMcpAICsharpFun_Features_LevelUp_ClassNotOnFileException"></a> Class ClassNotOnFileException

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A save was refused because a class in the hero's history is not on file.

```csharp
public sealed class ClassNotOnFileException : ArgumentException, ISerializable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[SystemException](https://learn.microsoft.com/dotnet/api/system.systemexception) ← 
[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) ← 
[ClassNotOnFileException](DndMcpAICsharpFun.Features.LevelUp.ClassNotOnFileException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

#### Inherited Members

[ArgumentException.ThrowIfNullOrEmpty\(string?, string?\)](https://learn.microsoft.com/dotnet/api/system.argumentexception.throwifnullorempty), 
[ArgumentException.ThrowIfNullOrWhiteSpace\(string?, string?\)](https://learn.microsoft.com/dotnet/api/system.argumentexception.throwifnullorwhitespace), 
[ArgumentException.Message](https://learn.microsoft.com/dotnet/api/system.argumentexception.message), 
[ArgumentException.ParamName](https://learn.microsoft.com/dotnet/api/system.argumentexception.paramname), 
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

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassNotOnFileException__ctor_System_String_"></a> ClassNotOnFileException\(string\)

A save was refused because a class in the hero's history is not on file.

```csharp
public ClassNotOnFileException(string className)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

