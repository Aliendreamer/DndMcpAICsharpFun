using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Langfuse;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace DndMcpAICsharpFun.Tests.Langfuse;

public class LangfuseCleanupWorkerTests
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 21, 0, 0, 0, TimeSpan.Zero));
    private readonly ILangfuseApi _api = Substitute.For<ILangfuseApi>();

    private LangfuseCleanupWorker NewWorker(int retentionDays = 30, ILogger<LangfuseCleanupWorker>? log = null)
    {
        var services = new ServiceCollection();
        services.AddTransient(_ => _api);
        var sp = services.BuildServiceProvider();
        return new LangfuseCleanupWorker(sp.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new LangfuseOptions { RetentionDays = retentionDays }), _clock, log ?? NullLogger<LangfuseCleanupWorker>.Instance);
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
                throw new TimeoutException("condition not met");
            await Task.Delay(10);
        }
    }

    // The worker registers its timers on its own thread, so advance in steps until it reacts.
    private async Task AdvanceUntil(TimeSpan step, Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
                throw new TimeoutException("condition not met");
            _clock.Advance(step);
            await Task.Delay(10);
        }
    }

    [Fact]
    public async Task Deletes_with_cutoff_now_minus_retention()
    {
        _api.DeleteTracesOlderThanAsync(Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>()).Returns(3);

        await NewWorker().RunOnceAsync(CancellationToken.None);

        await _api.Received(1).DeleteTracesOlderThanAsync(
            new DateTimeOffset(2026, 11, 21, 0, 0, 0, TimeSpan.Zero), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Runs_again_after_24_hours()
    {
        var worker = NewWorker();
        await worker.StartAsync(CancellationToken.None);
        await AdvanceUntil(TimeSpan.FromMinutes(1), () => worker.Passes >= 1);

        await AdvanceUntil(TimeSpan.FromHours(24), () => worker.Passes >= 2);
        await worker.StopAsync(CancellationToken.None);

        _api.ReceivedCalls().Count().Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task Failure_is_logged_and_next_run_still_happens()
    {
        _api.DeleteTracesOlderThanAsync(Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Throws(new HttpRequestException("down"));
        var worker = NewWorker();
        await worker.StartAsync(CancellationToken.None);
        await AdvanceUntil(TimeSpan.FromMinutes(1), () => worker.Passes >= 1);

        await AdvanceUntil(TimeSpan.FromHours(24), () => worker.Passes >= 2);
        await worker.StopAsync(CancellationToken.None);

        _api.ReceivedCalls().Count().Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task Timeout_is_a_warning_and_the_worker_keeps_its_schedule()
    {
        _api.DeleteTracesOlderThanAsync(Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Throws(new TaskCanceledException("timeout"));
        var log = new CapturingLogger();
        var worker = NewWorker(log: log);
        await worker.StartAsync(CancellationToken.None);
        await AdvanceUntil(TimeSpan.FromMinutes(1), () => worker.Passes >= 1);
        log.Warnings.Should().Be(1);

        await AdvanceUntil(TimeSpan.FromHours(24), () => worker.Passes >= 2);
        await worker.StopAsync(CancellationToken.None);

        log.Warnings.Should().BeGreaterThanOrEqualTo(2);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(40000)]
    public async Task Bad_retention_skips_the_run(int days)
    {
        var log = new CapturingLogger();

        await NewWorker(days, log).RunOnceAsync(CancellationToken.None);

        _api.ReceivedCalls().Should().BeEmpty();
        log.Warnings.Should().Be(1);
    }

    private sealed class CapturingLogger : ILogger<LangfuseCleanupWorker>
    {
        private int _warnings;
        public int Warnings => Volatile.Read(ref _warnings);
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
                Interlocked.Increment(ref _warnings);
        }
    }

    [Theory]
    [InlineData("false", "pk", "sk", "http://x")]
    [InlineData("true", "", "", "http://x")]
    [InlineData("true", "pk", "sk", "")]
    public void Not_registered_without_enabled_keys_or_url(string enabled, string pk, string sk, string url)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Langfuse:Enabled"] = enabled, ["Langfuse:PublicKey"] = pk, ["Langfuse:SecretKey"] = sk, ["Langfuse:ApiUrl"] = url,
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuseApi(config);

        services.Any(d => d.ServiceType == typeof(IHostedService)).Should().BeFalse();
    }

    [Fact]
    public void Registered_when_enabled_with_keys_and_url()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Langfuse:Enabled"] = "true", ["Langfuse:PublicKey"] = "pk", ["Langfuse:SecretKey"] = "sk", ["Langfuse:ApiUrl"] = "http://x",
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuseApi(config);

        services.Any(d => d.ServiceType == typeof(IHostedService)).Should().BeTrue();
    }
}
