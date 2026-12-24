using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Microsoft.Extensions.DependencyInjection;

using Polly;
using Polly.Registry;

using Qdrant.Client;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

public sealed class QdrantStartupRetryTests
{
    private static QdrantCollectionInitializer Build()
    {
        // Same pipeline definition as production, with the 3 s delay injected as zero.
        var services = new ServiceCollection();
        services.AddResiliencePipeline(
            QdrantStartupResilience.PipelineKey,
            b => QdrantStartupResilience.Configure(b, TimeSpan.Zero));
        var provider = services.BuildServiceProvider().GetRequiredService<ResiliencePipelineProvider<string>>();

        // The client is never touched: the tests drive the retry wrapper with their own operation.
        var client = new QdrantClient("localhost", 1);
        return new QdrantCollectionInitializer(
            client,
            Options.Create(new QdrantOptions()),
            new QdrantSparseState(),
            NullLogger<QdrantCollectionInitializer>.Instance,
            provider);
    }

    [Fact]
    public async Task Startup_waits_for_Qdrant_ten_times_and_stops_at_once_when_cancelled()
    {
        await Qdrant_startup_retries_then_succeeds();
        await Qdrant_startup_rethrows_after_10_attempts();
        await Qdrant_startup_does_not_retry_on_caller_cancellation();
    }

    private static async Task Qdrant_startup_retries_then_succeeds()
    {
        var sut = Build();
        var calls = 0;

        await sut.RunWithRetryAsync(
            _ =>
            {
                calls++;
                if (calls < 4) throw new InvalidOperationException("qdrant not ready");
                return Task.CompletedTask;
            },
            TestContext.Current.CancellationToken);

        calls.Should().Be(4);
    }

    private static async Task Qdrant_startup_rethrows_after_10_attempts()
    {
        var sut = Build();
        var calls = 0;

        var act = async () => await sut.RunWithRetryAsync(
            _ =>
            {
                calls++;
                throw new InvalidOperationException("qdrant down");
            },
            TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("qdrant down");
        calls.Should().Be(10);
    }

    private static async Task Qdrant_startup_does_not_retry_on_caller_cancellation()
    {
        var sut = Build();
        var calls = 0;
        using var cts = new CancellationTokenSource();

        var act = async () => await sut.RunWithRetryAsync(
            ct =>
            {
                calls++;
                cts.Cancel();
                ct.ThrowIfCancellationRequested();
                return Task.CompletedTask;
            },
            cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        calls.Should().Be(1);
    }
}