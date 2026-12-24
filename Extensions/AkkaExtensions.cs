using Akka.Actor;
using Akka.Hosting;
using Akka.Hosting.Logging;
using Akka.Persistence.Hosting;
using Akka.Persistence.Sql.Hosting;

using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;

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
                    // The journal shares the app's connection string, and so its pool. A look-only view session sets
                    // default_transaction_read_only on its connection and relies on Npgsql's reset on close (DISCARD ALL)
                    // to clear it before the pool hands the connection out again. "No Reset On Close" must never be set
                    // on this connection string, or a journal write could land on a read-only connection.
                    connectionString: pg.AppConnectionString(),
                    providerName: ProviderName.PostgreSQL15,
                    schemaName: PersistenceSchema,
                    autoInitialize: true);
            akka
                .WithCustomSerializer(FightSerializer.SerializerName, FightSerializer.BoundTypes, system => new FightSerializer(system))
                .WithActors((system, registry, _) =>
                    registry.Register<TablesActor>(system.ActorOf(Props.Create(() => new TablesActor(sp)), "tables")));
            configure?.Invoke(akka, sp);
        });
        services.AddSingleton<ITableNotifier, TableNotifier>();
        services.AddSingleton<IHeroExhaustion, HeroExhaustionReader>();
        // The one door pages use; it lives here because it needs the table actors registered above.
        services.AddSingleton<FightService>();
        services.AddSingleton<IFightHeroHp, FightHeroHp>();
        services.AddSingleton<IFightHeroMax, FightHeroMax>();
        services.AddSingleton<IFightLateHeroes, FightLateHeroes>();
        services.AddSingleton<RollService>();
        // After the actor system's own hosted service, so its tables exist; it does not hold the start.
        services.AddHostedService<FightJournalCleanup>();
        return services;
    }
}