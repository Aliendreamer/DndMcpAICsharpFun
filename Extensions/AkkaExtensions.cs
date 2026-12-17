using Akka.Hosting;
using Akka.Hosting.Logging;
using Akka.Persistence.Hosting;
using Akka.Persistence.Sql.Hosting;

using DndMcpAICsharpFun.Infrastructure.Postgres;

using LinqToDB;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Extensions;

/// <summary>The Akka.NET actor system inside the host: one process, no cluster, journal and snapshots in Postgres.</summary>
internal static class AkkaExtensions
{
    internal const string SystemName = "dnd";

    /// <summary>The Postgres schema Akka journals into; the migration creates it, Akka makes the tables in it.</summary>
    internal const string PersistenceSchema = "akka";

    /// <summary>
    /// Adds the actor system. Persistence uses the runtime login (<c>dnd_app</c>), never the owner login, and Akka logs
    /// through the host logger at Warning. <paramref name="configure"/> registers the actors.
    /// </summary>
    internal static IServiceCollection AddDndAkka(
        this IServiceCollection services, Action<AkkaConfigurationBuilder, IServiceProvider>? configure = null)
    {
        services.AddAkka(SystemName, (akka, sp) =>
        {
            var pg = sp.GetRequiredService<IOptions<PostgresOptions>>().Value;
            akka
                .ConfigureLoggers(setup =>
                {
                    setup.LogLevel = Akka.Event.LogLevel.WarningLevel;
                    setup.ClearLoggers();
                    setup.AddLoggerFactory();
                })
                .WithSqlPersistence(
                    connectionString: pg.AppConnectionString(),
                    providerName: ProviderName.PostgreSQL15,
                    schemaName: PersistenceSchema,
                    autoInitialize: true);
            configure?.Invoke(akka, sp);
        });
        return services;
    }
}