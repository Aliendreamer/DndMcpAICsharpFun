# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContextDesignTimeFactory"></a> Class AppDbContextDesignTimeFactory

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence](DndMcpAICsharpFun.Infrastructure.Persistence.md)  
Assembly: DndMcpAICsharpFun.dll  

Design-time factory so `dotnet ef migrations` can build the model without the host.

```csharp
public sealed class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AppDbContextDesignTimeFactory](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContextDesignTimeFactory.md)

#### Implements

[IDesignTimeDbContextFactory<AppDbContext\>](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.design.idesigntimedbcontextfactory\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContextDesignTimeFactory_CreateDbContext_System_String___"></a> CreateDbContext\(string\[\]\)

Creates a new instance of a derived context.

```csharp
public AppDbContext CreateDbContext(string[] args)
```

#### Parameters

`args` [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

Arguments provided by the design-time service.

#### Returns

 [AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)

An instance of `AppDbContext`.

