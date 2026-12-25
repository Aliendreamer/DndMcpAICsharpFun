# <a id="DndMcpAICsharpFun_Infrastructure_Persistence"></a> Namespace DndMcpAICsharpFun.Infrastructure.Persistence

### Namespaces

 [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)

### Classes

 [AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)

The single EF Core context for the application: ingestion records plus the
user-facing companion data (users, campaigns, heroes, snapshots, chat).

 [AppDbContextDesignTimeFactory](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContextDesignTimeFactory.md)

Design-time factory so `dotnet ef migrations` can build the model without the host.

 [LikePattern](DndMcpAICsharpFun.Infrastructure.Persistence.LikePattern.md)

Builds <code>ILIKE</code> patterns from user-typed text, so a typed <code>%</code> or <code>_</code> matches itself.

