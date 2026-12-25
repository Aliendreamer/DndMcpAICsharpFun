# <a id="DndMcpAICsharpFun_Features_Library_ReadingPositionSaver"></a> Class ReadingPositionSaver

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

Writes one reader's positions one at a time, in the order asked, so a slow save of an older page cannot
land after a newer one. Each open reader owns its own instance. A write that fails or times out does not hold up
the next one, and its exception reaches only its own caller. While <code class="paramref">isReadOnly</code> says the session is
look-only (an admin viewing), nothing is written.

```csharp
public sealed class ReadingPositionSaver
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReadingPositionSaver](DndMcpAICsharpFun.Features.Library.ReadingPositionSaver.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Library_ReadingPositionSaver__ctor_DndMcpAICsharpFun_Features_Library_IReadingPositionRepository_System_TimeProvider_System_Func_System_Boolean__"></a> ReadingPositionSaver\(IReadingPositionRepository, TimeProvider, Func<bool\>?\)

Writes one reader's positions one at a time, in the order asked, so a slow save of an older page cannot
land after a newer one. Each open reader owns its own instance. A write that fails or times out does not hold up
the next one, and its exception reaches only its own caller. While <code class="paramref">isReadOnly</code> says the session is
look-only (an admin viewing), nothing is written.

```csharp
public ReadingPositionSaver(IReadingPositionRepository positions, TimeProvider time, Func<bool>? isReadOnly = null)
```

#### Parameters

`positions` [IReadingPositionRepository](DndMcpAICsharpFun.Features.Library.IReadingPositionRepository.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`isReadOnly` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_ReadingPositionSaver_SaveAsync_System_Int64_System_String_System_Int32_"></a> SaveAsync\(long, string, int\)

Stores the page after every earlier call has finished. Each write is capped, so leaving cannot hang.

```csharp
public Task SaveAsync(long userId, string bookKey, int pdfPage)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`pdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

