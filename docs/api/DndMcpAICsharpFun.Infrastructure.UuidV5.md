# <a id="DndMcpAICsharpFun_Infrastructure_UuidV5"></a> Class UuidV5

Namespace: [DndMcpAICsharpFun.Infrastructure](DndMcpAICsharpFun.Infrastructure.md)  
Assembly: DndMcpAICsharpFun.dll  

Generates RFC 4122 version-5 (SHA-1 name-based) UUIDs.

```csharp
public static class UuidV5
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UuidV5](DndMcpAICsharpFun.Infrastructure.UuidV5.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_UuidV5_Create_System_Guid_System_Byte___"></a> Create\(Guid, byte\[\]\)

Computes a deterministic UUID v5 from <code class="paramref">namespaceId</code> and
a UTF-8 <code class="paramref">name</code> byte array.

```csharp
public static Guid Create(Guid namespaceId, byte[] name)
```

#### Parameters

`namespaceId` [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

`name` [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

#### Returns

 [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

#### Remarks

The .NET `Guid` type stores bytes in mixed-endian order.  This
method converts to/from big-endian network byte order as required by
RFC 4122 §4.3 before and after the SHA-1 hash so that the result is
identical to any standards-conformant UUID v5 implementation.

