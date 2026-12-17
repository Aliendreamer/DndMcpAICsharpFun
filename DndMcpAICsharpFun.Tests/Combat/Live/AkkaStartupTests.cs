using Akka.Actor;
using Akka.Hosting;
using Akka.Persistence;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Infrastructure.Postgres;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Akka runs inside the host on its own schema, as the runtime login, and a persistent actor recovers.</summary>
[Collection("postgres")]
public sealed class AkkaStartupTests(PostgresFixture pg)
{
    private sealed record Store(string Value);

    private sealed record ReadAll;

    private sealed class Probe : ReceivePersistentActor
    {
        private readonly List<string> _values = [];

        public Probe(string id)
        {
            PersistenceId = id;
            Recover<Store>(e => _values.Add(e.Value));
            Command<Store>(e => Persist(e, stored =>
            {
                _values.Add(stored.Value);
                Sender.Tell(stored);
            }));
            Command<ReadAll>(_ => Sender.Tell(_values.ToArray()));
        }

        public override string PersistenceId { get; }
    }

    private sealed class ProbeRef;

    private async Task<IHost> StartAsync(string id)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddSingleton(Options.Create(pg.OptionsFor(PostgresFixture.AppRole, PostgresFixture.AppRole)));
        builder.Services.AddDndAkka((akka, _) => akka.WithActors((system, registry, _) =>
            registry.Register<ProbeRef>(system.ActorOf(Props.Create(() => new Probe(id)), "probe"))));
        var host = builder.Build();
        await host.StartAsync(TestContext.Current.CancellationToken);
        return host;
    }

    [Fact]
    public async Task Persistent_actor_recovers_after_the_host_restarts()
    {
        var id = $"probe-{Guid.NewGuid():N}";
        var ct = TestContext.Current.CancellationToken;

        using (var first = await StartAsync(id))
        {
            var probe = await first.Services.GetRequiredService<IRequiredActor<ProbeRef>>().GetAsync(ct);
            await probe.Ask<Store>(new Store("a"), TimeSpan.FromSeconds(10), ct);
            await probe.Ask<Store>(new Store("b"), TimeSpan.FromSeconds(10), ct);
            await first.StopAsync(ct);
        }

        using var second = await StartAsync(id);
        var again = await second.Services.GetRequiredService<IRequiredActor<ProbeRef>>().GetAsync(ct);
        var values = await again.Ask<string[]>(new ReadAll(), TimeSpan.FromSeconds(10), ct);
        values.Should().Equal("a", "b");
        await second.StopAsync(ct);
    }

    [Fact]
    public async Task Host_stops_within_ten_seconds()
    {
        using var host = await StartAsync($"probe-{Guid.NewGuid():N}");
        var started = System.Diagnostics.Stopwatch.StartNew();
        await host.StopAsync(TestContext.Current.CancellationToken);
        started.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(10));
    }
}