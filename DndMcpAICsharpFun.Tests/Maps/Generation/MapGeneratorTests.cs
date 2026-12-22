using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Maps.Generation;
using DndMcpAICsharpFun.Tests.Di;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Maps.Generation;

public sealed class MapGeneratorTests
{
    private const string Secret = "zzqx-hidden-lair";

    private static readonly TimeSpan Soon = TimeSpan.FromSeconds(10);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static MapRequest Request(
        string description = "A flooded crypt", MapKind kind = MapKind.Dungeon, MapShape shape = MapShape.Square) =>
        new(description, kind, MapPlace.Underground, MapLight.Torchlight, shape);

    private static async Task<string> ReasonAsync(Task<MapDrawing> drawing) =>
        await drawing.WaitAsync(Soon, Ct) switch
        {
            MapNotDrawn not => not.Reason,
            MapPicture => "a picture",
        };

    private static readonly string[] CleanUp =
        ["comfy POST /history", "comfy POST /free", "comfy GET /system_stats"];

    private static readonly string[] StopAndCleanUp =
    [
        "comfy POST /queue", "comfy POST /interrupt", "comfy POST /history", "comfy POST /free", "comfy GET /system_stats",
        // Once more: the stopped prompt may have reached the history only after the first time.
        "comfy POST /history",
    ];

    /// <summary>The turn is open: a chat request goes in at once.</summary>
    private static void ShouldBeOpen(DrawingRig rig)
    {
        var chat = rig.Turn.EnterAsync(Ct);
        chat.IsCompletedSuccessfully.Should().BeTrue("the turn must open again");
        chat.Result.Dispose();
    }

    [Fact]
    public async Task A_drawing_unloads_chat_draws_frees_the_card_and_opens_the_turn()
    {
        using var rig = new DrawingRig();

        var drawn = await rig.Generator().DrawAsync(1, 2, Request(shape: MapShape.Wide), Ct).WaitAsync(Soon, Ct);

        var picture = drawn switch { MapPicture p => p, MapNotDrawn not => throw new InvalidOperationException(not.Reason) };
        (picture.Width, picture.Height).Should().Be((1216, 832));
        var id = rig.Servers.Calls.Single(c => c.StartsWith("comfy GET /history/", StringComparison.Ordinal));
        rig.Servers.Calls.Should().Equal(
        [
            "comfy GET /queue",
            "ollama GET /api/ps", "ollama POST /api/generate", "ollama GET /api/ps",
            "comfy GET /system_stats", "comfy POST /prompt", id, "comfy GET /view",
            .. CleanUp,
        ]);
        ShouldBeOpen(rig);
    }

    [Fact]
    public async Task Each_choice_reaches_the_workflow_and_each_drawing_has_its_own_seed()
    {
        using var rig = new DrawingRig();
        var generator = rig.Generator();
        var request = Request("A tavern", MapKind.Building, MapShape.Tall);

        (await ReasonAsync(generator.DrawAsync(1, 2, request, Ct))).Should().Be("a picture");
        (await ReasonAsync(generator.DrawAsync(1, 2, request, Ct))).Should().Be("a picture");

        var (first, second) = (rig.Servers.Workflows.First(), rig.Servers.Workflows.Last());
        first.AsObject().Select(n => n.Key).Should().BeEquivalentTo("28", "30", "29", "27", "33", "13", "11", "3", "8", "9");
        first["27"]!["inputs"]!["text"]!.GetValue<string>().Should().Be(MapPrompt.Build(request));
        first["13"]!["inputs"]!["width"]!.GetValue<int>().Should().Be(832);
        first["13"]!["inputs"]!["height"]!.GetValue<int>().Should().Be(1216);
        first["3"]!["inputs"]!["steps"]!.GetValue<int>().Should().Be(8);
        first["3"]!["inputs"]!["sampler_name"]!.GetValue<string>().Should().Be("res_multistep");
        first["3"]!["inputs"]!["seed"]!.GetValue<long>()
            .Should().NotBe(second["3"]!["inputs"]!["seed"]!.GetValue<long>());
    }

    [Theory]
    [InlineData("", MapGenerator.NoDescription)]
    [InlineData(" \n ", MapGenerator.NoDescription)]
    [InlineData(null, MapGenerator.DescriptionTooLong)]
    public async Task A_description_of_1_to_500_characters_is_needed(string? description, string sentence)
    {
        using var rig = new DrawingRig();

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request(description ?? new string('x', 501)), Ct)))
            .Should().Be(sentence);

        rig.Servers.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task Five_hundred_characters_and_the_space_around_them_are_fine()
    {
        using var rig = new DrawingRig();

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request($"  {new string('x', 500)}\n"), Ct)))
            .Should().Be("a picture");
    }

    [Fact]
    public async Task Who_may_not_add_is_told_first()
    {
        using var rig = new DrawingRig();
        rig.Maps.Refusal = MapService.NotAllowed;

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request(""), Ct))).Should().Be(MapService.NotAllowed);

        rig.Servers.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task An_error_from_the_image_server_gives_a_sentence_and_chat_runs_again()
    {
        using var rig = new DrawingRig();
        var chat = new TaskCompletionSource<Task<IDisposable>>();
        rig.Servers.HistoryAnswer = id =>
        {
            chat.TrySetResult(rig.Turn.EnterAsync(Ct).AsTask());
            return FakeServers.Failed(id);
        };

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request(), Ct))).Should().Be(MapGenerator.Failed);

        (await (await chat.Task).WaitAsync(Soon, Ct)).Dispose();
        rig.Servers.ComfyCalls.Should().NotContain("comfy POST /interrupt").And.ContainInOrder(CleanUp);
        ShouldBeOpen(rig);
    }

    [Fact]
    public async Task The_image_server_dying_in_the_middle_gives_a_sentence_and_chat_runs_again()
    {
        using var rig = new DrawingRig();
        Task<IDisposable>? chat = null;
        var waited = false;
        rig.Servers.HistoryAnswer = _ =>
        {
            chat = rig.Turn.EnterAsync(Ct).AsTask();
            waited = !chat.IsCompleted;
            rig.Servers.Died = true;
            throw new HttpRequestException("connection reset");
        };

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request(), Ct))).Should().Be(MapGenerator.Failed);

        waited.Should().BeTrue();
        (await chat!.WaitAsync(Soon, Ct)).Dispose();
        ShouldBeOpen(rig);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(600)]
    [InlineData(0)]
    public async Task A_drawing_over_the_limit_is_stopped_and_chat_runs_again(int? configured)
    {
        var clock = new FakeTimeProvider();
        using var rig = new DrawingRig(clock, configured);
        rig.Servers.NothingLoaded = true;
        rig.Servers.HistoryAnswer = _ => "{}";
        var drawing = rig.Generator().DrawAsync(1, 2, Request(), Ct);
        await rig.Servers.Drawing.Task.WaitAsync(Soon, Ct);
        var chat = rig.Turn.EnterAsync(Ct).AsTask();
        chat.IsCompleted.Should().BeFalse();

        clock.Advance(TimeSpan.FromSeconds(181));

        (await ReasonAsync(drawing)).Should().Be(MapGenerator.TooSlow);
        (await chat.WaitAsync(Soon, Ct)).Dispose();
        rig.Servers.ComfyCalls.Should().ContainInOrder(StopAndCleanUp);
    }

    [Fact]
    public async Task A_shorter_limit_of_the_config_counts()
    {
        var clock = new FakeTimeProvider();
        using var rig = new DrawingRig(clock, 30);
        rig.Servers.NothingLoaded = true;
        rig.Servers.HistoryAnswer = _ => "{}";
        var drawing = rig.Generator().DrawAsync(1, 2, Request(), Ct);
        await rig.Servers.Drawing.Task.WaitAsync(Soon, Ct);

        clock.Advance(TimeSpan.FromSeconds(31));

        (await ReasonAsync(drawing)).Should().Be(MapGenerator.TooSlow);
    }

    [Fact]
    public async Task A_stopped_drawing_is_taken_back_and_chat_runs_again()
    {
        using var rig = new DrawingRig();
        rig.Servers.HistoryAnswer = _ => "{}";
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        var drawing = rig.Generator().DrawAsync(1, 2, Request(), stop.Token);
        await rig.Servers.Drawing.Task.WaitAsync(Soon, Ct);
        var chat = rig.Turn.EnterAsync(Ct).AsTask();
        chat.IsCompleted.Should().BeFalse();

        await stop.CancelAsync();

        (await ReasonAsync(drawing)).Should().Be(MapGenerator.Stopped);
        (await chat.WaitAsync(Soon, Ct)).Dispose();
        rig.Servers.ComfyCalls.Should().ContainInOrder(StopAndCleanUp);
    }

    [Fact]
    public async Task Stopped_while_waiting_for_a_chat_answer_sends_nothing_to_the_image_server()
    {
        using var rig = new DrawingRig();
        using var answering = await rig.Turn.EnterAsync(Ct);
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        var drawing = rig.Generator().DrawAsync(1, 2, Request(), stop.Token);
        await UntilClosedAsync(rig);

        await stop.CancelAsync();

        (await ReasonAsync(drawing)).Should().Be(MapGenerator.Stopped);
        rig.Servers.Calls.Should().Equal("comfy GET /queue");
        ShouldBeOpen(rig);
    }

    [Fact]
    public async Task An_image_server_that_is_down_leaves_the_chat_model_loaded()
    {
        using var rig = new DrawingRig();
        rig.Servers.Down = true;

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request(), Ct))).Should().Be(MapGenerator.ServerDown);

        rig.Servers.Calls.Should().Equal("comfy GET /queue");
        ShouldBeOpen(rig);
    }

    [Fact]
    public async Task A_second_drawing_is_refused()
    {
        using var rig = new DrawingRig();
        rig.Servers.HistoryAnswer = _ => "{}";
        var generator = rig.Generator();
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        var first = generator.DrawAsync(1, 2, Request(), stop.Token);
        await rig.Servers.Drawing.Task.WaitAsync(Soon, Ct);

        (await ReasonAsync(generator.DrawAsync(3, 4, Request(), Ct))).Should().Be(MapGenerator.Busy);

        await stop.CancelAsync();
        (await ReasonAsync(first)).Should().Be(MapGenerator.Stopped);
        rig.Servers.HistoryAnswer = null;
        (await ReasonAsync(generator.DrawAsync(3, 4, Request(), Ct))).Should().Be("a picture");
    }

    [Fact]
    public async Task None_during_an_eval()
    {
        using var rig = new DrawingRig();
        rig.EvalRunning = true;
        var generator = rig.Generator();

        (await ReasonAsync(generator.DrawAsync(1, 2, Request(), Ct))).Should().Be(MapGenerator.EvalRunning);
        rig.Servers.Calls.Should().BeEmpty();

        rig.EvalRunning = false;
        (await ReasonAsync(generator.DrawAsync(1, 2, Request(), Ct))).Should().Be("a picture");
    }

    [Fact]
    public async Task The_card_is_waited_for_until_the_image_server_has_given_it_back()
    {
        using var rig = new DrawingRig();
        // Before the drawing, then: the model still there, and back within 512 MiB.
        foreach (var free in new long[] { 800, 6500 }) rig.Servers.FreeMiB.Enqueue(free);

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request(), Ct))).Should().Be("a picture");

        rig.Servers.ComfyCalls.Count(c => c == "comfy GET /system_stats").Should().Be(3);
    }

    [Fact]
    public async Task A_card_that_is_not_given_back_is_waited_for_10_seconds_only()
    {
        var clock = new FakeTimeProvider();
        using var rig = new DrawingRig(clock);
        rig.Servers.NothingLoaded = true;
        rig.Servers.FreeMiB.Enqueue(800);

        var drawing = rig.Generator().DrawAsync(1, 2, Request(), Ct);
        // The clock stands still until the card is asked back, so a busy machine cannot use up the drawing's own limit.
        while (!drawing.IsCompleted && !rig.Servers.ComfyCalls.Contains("comfy POST /free")) await Task.Delay(5, Ct);
        for (var i = 0; i < 60 && !drawing.IsCompleted; i++)
        {
            clock.Advance(TimeSpan.FromMilliseconds(500));
            await Task.Delay(5, Ct);
        }

        (await ReasonAsync(drawing.WaitAsync(TimeSpan.FromSeconds(30), Ct))).Should().Be("a picture");
        // Once before the drawing, then every half second for 10 seconds at most.
        rig.Servers.ComfyCalls.Count(c => c == "comfy GET /system_stats").Should().BeInRange(3, 22);
        ShouldBeOpen(rig);
    }

    [Theory]
    [InlineData(MapImages.MaxBytes + 1)]
    [InlineData(8)]
    public async Task A_file_that_is_too_large_or_no_picture_gives_a_sentence(int bytes)
    {
        using var rig = new DrawingRig();
        rig.Servers.View = new byte[bytes];

        (await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request(), Ct))).Should().Be(MapGenerator.Failed);

        ShouldBeOpen(rig);
    }

    [Theory]
    [InlineData("success")]
    [InlineData("refused")]
    [InlineData("error")]
    [InlineData("died")]
    [InlineData("unreadable")]
    public async Task The_description_is_in_no_log_line(string outcome)
    {
        using var rig = new DrawingRig();
        if (outcome == "refused") rig.Servers.QueueRefusal = $$"""{"error":"bad prompt {{Secret}}"}""";
        if (outcome == "error")
            rig.Servers.HistoryAnswer = id => FakeServers.Failed(id, Secret);
        if (outcome == "died")
            rig.Servers.HistoryAnswer = _ =>
            {
                rig.Servers.Died = true;
                throw new HttpRequestException("connection reset");
            };
        // A parser's error names what it could not read.
        if (outcome == "unreadable") rig.Servers.HistoryAnswer = _ => $$"""{"{{Secret}}":5}""";

        var reason = await ReasonAsync(rig.Generator().DrawAsync(1, 2, Request($"A {Secret} crypt"), Ct));

        reason.Should().Be(outcome == "success" ? "a picture" : MapGenerator.Failed);
        rig.Logs.Lines.Should().Contain(l => l.Category.StartsWith("System.Net.Http.HttpClient.comfyui"));
        rig.Logs.Lines.Should().NotContain(l => l.Line.Contains(Secret));
        if (outcome != "success")
            rig.Logs.Lines.Should().Contain(l => l.Category.EndsWith(nameof(MapGenerator)), "a failure is logged by its type");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("comfyui:8188")]
    public async Task Without_an_address_nothing_is_configured_and_nothing_is_drawn(string? baseUrl)
    {
        using var rig = new DrawingRig(baseUrl: baseUrl);
        var generator = rig.Generator();

        generator.Configured.Should().BeFalse();
        (await ReasonAsync(generator.DrawAsync(1, 2, Request(), Ct))).Should().Be(MapGenerator.ServerDown);
        rig.Servers.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task The_image_servers_client_never_sends_a_request_twice()
    {
        using var rig = new DrawingRig();
        rig.Servers.QueueRefusal = "{}";
        using var client = rig.Services.GetRequiredService<IHttpClientFactory>().CreateClient(ComfyUiClient.ClientName);

        var response = await client.PostAsync("prompt", new StringContent("{}"), Ct);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        client.Timeout.Should().Be(Timeout.InfiniteTimeSpan);
        rig.Services.GetRequiredService<IMapGenerator>().Configured.Should().BeTrue();
    }

    [Fact]
    public async Task The_apps_container_builds_the_generator_and_its_eval_question()
    {
        var config = new ConfigurationBuilder()
            .AddConfiguration(FullContainerScopeValidationTests.BuildMinimalConfig())
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["McpClient:Url"] = "http://localhost/mcp",
                ["MapGeneration:BaseUrl"] = "http://comfy.test",
            })
            .Build();
        var services = FullContainerScopeValidationTests.BuildServiceCollection(config);
        services.AddSingleton<IConfiguration>(config);
        services.AddSingleton<IMapService>(new FakeMapService());
        await using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IMapGenerator>().Configured.Should().BeTrue();
        provider.GetRequiredService<EvalRunService>().IsRunning.Should().BeFalse();
    }

    private static async Task UntilClosedAsync(DrawingRig rig)
    {
        for (var i = 0; i < 1000; i++)
        {
            using var probe = CancellationTokenSource.CreateLinkedTokenSource(Ct);
            var entering = rig.Turn.EnterAsync(probe.Token).AsTask();
            if (!entering.IsCompleted)
            {
                await probe.CancelAsync();
                return;
            }
            (await entering).Dispose();
            await Task.Delay(5, Ct);
        }
        throw new TimeoutException("the drawing never closed the turn");
    }
}
