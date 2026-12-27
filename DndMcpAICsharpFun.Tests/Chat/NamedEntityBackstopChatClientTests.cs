using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class NamedEntityBackstopChatClientTests
{
    private const string Devourer = "mm14.monster.intellect-devourer";

    private sealed class Recorder : IChatClient
    {
        public List<ChatMessage> Seen = [];
        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Seen = [.. messages];
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));
        }
        public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            Seen = [.. messages];
            await Task.Yield();
            yield return new ChatResponseUpdate(ChatRole.Assistant, "ok");
        }
        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    private sealed class Tool
    {
        public int Calls;
        public string? LastSection;
        public bool LastIncludeLore;
        public Func<string, string> Result = id => $"{{\"id\":\"{id}\",\"name\":\"X\",\"canonicalText\":\"text of {id}\"}}";
        public ChatOptions Options => new()
        {
            Tools = [AIFunctionFactory.Create((string id, string? section = null, bool includeLore = false) =>
            {
                Calls++; LastSection = section; LastIncludeLore = includeLore; return Result(id);
            }, "get_entity")],
        };
    }

    private const string DevourQuestion = "After a failed save against Devour Intellect, which dice are rolled?";

    private static List<ChatMessage> AfterToolResult(string question = DevourQuestion, string result = "Saving throws. Roll a d20 …") =>
    [
        new(ChatRole.System, "persona"),
        new(ChatRole.User, question),
        new(ChatRole.Assistant, [new FunctionCallContent("c1", "search_entities", new Dictionary<string, object?> { ["query"] = "saving throw" })]),
        new(ChatRole.Tool, [new FunctionResultContent("c1", result)]),
    ];

    private static Func<string, CancellationToken, Task<IReadOnlyList<NamedMatch>>> Names(params string?[] ids) =>
        (_, _) => Task.FromResult<IReadOnlyList<NamedMatch>>([.. ids.OfType<string>().Select(i => new NamedMatch(i, 1, null))]);

    private static Func<string, CancellationToken, Task<IReadOnlyList<NamedMatch>>> Matches(params NamedMatch[] m) =>
        (_, _) => Task.FromResult<IReadOnlyList<NamedMatch>>(m);

    /// <summary>"Concentrating on Haste": the model read the spell and made up the DC of the concentration save.</summary>
    [Fact]
    public async Task A_named_rule_is_added_only_when_the_model_looked_up_only_things()
    {
        const string rule = "phb14.rule.concentration";
        const string haste = "{\"id\":\"phb14.spell.haste\"}";
        (string Tool, string Result, string? RuleId, bool Added)[] rows =
        [
            ("get_entity", haste, rule, true),
            ("search_entities", haste, rule, true),
            ("ask_rules", "Concentration. Some spells require …", rule, false),
            ("search_entities", $"{{\"id\":\"{rule}\"}}", rule, false),
            ("get_entity", haste, null, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (called, result, ruleId, expected) in rows)
        {
            var inner = new Recorder();
            List<ChatMessage> trace = [];
            var options = new Tool().Options;
            options.AdditionalProperties = new() { [NamedEntityBackstopChatClient.AddedKey] = trace };
            List<ChatMessage> messages =
            [
                new(ChatRole.User, "I am concentrating on Haste and take 34 damage"),
                new(ChatRole.Assistant, [new FunctionCallContent("c1", called)]),
                new(ChatRole.Tool, [new FunctionResultContent("c1", result)]),
            ];

            await new NamedEntityBackstopChatClient(
                    inner, Names("phb14.spell.haste"), namedRuleId: (_, _, _) => Task.FromResult(ruleId))
                .GetResponseAsync(messages, options, TestContext.Current.CancellationToken);

            var because = $"the model called {called} and got {result}, and the question names {ruleId ?? "no rule"}";
            static bool Holds(IEnumerable<ChatMessage> list) => list.SelectMany(m => m.Contents).OfType<FunctionResultContent>()
                .Any(r => r.CallId == NamedEntityBackstopChatClient.RuleCallId && r.Result!.ToString()!.Contains(rule));
            Holds(inner.Seen).Should().Be(expected, because);
            Holds(trace).Should().Be(expected, because);
        }
    }

    [Fact]
    public async Task Backstop_CacheKeyIncludesTheSection()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var heading = "flurry of blows";
        var client = new NamedEntityBackstopChatClient(inner, (_, _) =>
            Task.FromResult<IReadOnlyList<NamedMatch>>([new NamedMatch("phb14.class.monk", 12, heading)]));
        await client.GetResponseAsync(AfterToolResult("Flurry of Blows?"), tool.Options, TestContext.Current.CancellationToken);
        await client.GetResponseAsync(AfterToolResult("Flurry of Blows?"), tool.Options, TestContext.Current.CancellationToken);
        tool.Calls.Should().Be(1);

        heading = "step of the wind";
        await client.GetResponseAsync(AfterToolResult("Flurry of Blows?"), tool.Options, TestContext.Current.CancellationToken);
        tool.Calls.Should().Be(2);
        tool.LastSection.Should().Be("step of the wind");
    }

    [Fact]
    public async Task A_copy_from_another_book_already_in_the_results_adds_nothing()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var messages = AfterToolResult("Tell me about Yuan-ti", "{\"id\":\"mpmm.monster.yuan-ti-abomination\"}");

        await new NamedEntityBackstopChatClient(inner, Names("mm14.monster.yuan-ti-abomination", "mpmm.monster.yuan-ti-abomination"))
            .GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
        tool.Calls.Should().Be(0);
    }

    [Fact]
    public async Task An_id_that_only_prefixes_a_longer_id_in_the_results_is_still_added()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var messages = AfterToolResult("What does Shield do?", "{\"id\":\"phb14.spell.shield-of-faith\"}");

        await new NamedEntityBackstopChatClient(inner, Names("phb14.spell.shield")).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().HaveCount(messages.Count + 2);
        tool.Calls.Should().Be(1);
    }

    [Fact]
    public async Task A_named_entry_missing_from_the_tool_results_is_added_as_an_app_lookup()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var messages = AfterToolResult();

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        AssertPairAdded(inner.Seen);
        messages.Should().HaveCount(4, "the caller's list is not changed");
    }

    private static void AssertPairAdded(List<ChatMessage> seen)
    {
        seen.Should().HaveCount(6);
        var call = seen[4].Contents.OfType<FunctionCallContent>().Single();
        call.CallId.Should().Be(NamedEntityBackstopChatClient.CallId);
        call.Name.Should().Be("get_entity");
        call.Arguments!["id"].Should().Be(Devourer);
        seen[5].Role.Should().Be(ChatRole.Tool);
        var result = seen[5].Contents.OfType<FunctionResultContent>().Single();
        result.CallId.Should().Be(NamedEntityBackstopChatClient.CallId);
        result.Result!.ToString().Should().Contain(Devourer);
    }

    [Fact]
    public async Task An_entry_named_only_in_an_earlier_turn_is_still_added()
    {
        var inner = new Recorder();
        var tool = new Tool();
        List<ChatMessage> messages =
        [
            new(ChatRole.User, "first question"),
            new(ChatRole.Assistant, [new FunctionCallContent("c0", "search_entities")]),
            new(ChatRole.Tool, [new FunctionResultContent("c0", $"{{\"id\":\"{Devourer}\"}}")]),
            new(ChatRole.Assistant, "answer"),
            .. AfterToolResult().Skip(1),
        ];

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().HaveCount(messages.Count + 2);
        tool.Calls.Should().Be(1);
    }

    [Fact]
    public async Task Nothing_is_added_without_a_named_entry_a_tool_result_last_or_get_entity_offered()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var namesNothing = AfterToolResult("Do I get death saving throws?");

        await new NamedEntityBackstopChatClient(inner, Names()).GetResponseAsync(namesNothing, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(namesNothing);

        var lookups = 0;
        List<ChatMessage> noToolResult = [new(ChatRole.System, "persona"), new(ChatRole.User, DevourQuestion)];

        await new NamedEntityBackstopChatClient(inner, (_, _) => { lookups++; return Task.FromResult<IReadOnlyList<NamedMatch>>([new NamedMatch(Devourer, 1, null)]); })
            .GetResponseAsync(noToolResult, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(noToolResult);
        lookups.Should().Be(0);
        tool.Calls.Should().Be(0);

        var messages = AfterToolResult();

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, new ChatOptions { Tools = [] }, TestContext.Current.CancellationToken);
        inner.Seen.Should().Equal(messages);

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, cancellationToken: TestContext.Current.CancellationToken);
        inner.Seen.Should().Equal(messages);
    }

    [Fact]
    public async Task A_backstop_pair_already_in_the_request_is_not_added_twice()
    {
        var inner = new Recorder();
        var tool = new Tool();
        List<ChatMessage> messages =
        [
            .. AfterToolResult(),
            new(ChatRole.Assistant, [new FunctionCallContent(NamedEntityBackstopChatClient.CallId, "get_entity", new Dictionary<string, object?> { ["id"] = Devourer })]),
            new(ChatRole.Tool, [new FunctionResultContent(NamedEntityBackstopChatClient.CallId, "x")]),
        ];

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
        tool.Calls.Should().Be(0);
    }

    [Fact]
    public async Task A_long_entry_is_cut_at_the_cap()
    {
        var inner = new Recorder();
        var tool = new Tool { Result = _ => new string('a', 200) };

        await new NamedEntityBackstopChatClient(inner, Names(Devourer), maxChars: 50).GetResponseAsync(AfterToolResult(), tool.Options, TestContext.Current.CancellationToken);

        var text = inner.Seen[^1].Contents.OfType<FunctionResultContent>().Single().Result!.ToString()!;
        text.Length.Should().Be(50);
        text.Should().EndWith("…");
    }

    [Fact]
    public async Task A_not_found_entry_is_fetched_once_across_rounds()
    {
        var inner = new Recorder();
        var tool = new Tool { Result = id => $"Entity not found: {id}" };
        var messages = AfterToolResult();
        var client = new NamedEntityBackstopChatClient(inner, Names(Devourer));

        await client.GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);
        await client.GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
        tool.Calls.Should().Be(1);
    }

    [Fact]
    public async Task A_failing_lookup_or_tool_leaves_the_request_unchanged()
    {
        var messages = AfterToolResult();

        var inner = new Recorder();
        await new NamedEntityBackstopChatClient(inner, (_, _) => throw new InvalidOperationException("boom"))
            .GetResponseAsync(messages, new Tool().Options, TestContext.Current.CancellationToken);
        inner.Seen.Should().Equal(messages);

        var inner2 = new Recorder();
        var tool = new Tool { Result = _ => throw new InvalidOperationException("boom") };
        await new NamedEntityBackstopChatClient(inner2, Names(Devourer)).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);
        inner2.Seen.Should().Equal(messages);
    }

    [Fact]
    public async Task The_streaming_path_adds_the_entry_too()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await foreach (var _ in new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetStreamingResponseAsync(AfterToolResult(), tool.Options, TestContext.Current.CancellationToken)) { }

        AssertPairAdded(inner.Seen);
    }

    [Fact]
    public async Task The_added_pair_is_collected_once_even_across_two_rounds()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var added = new List<ChatMessage>();
        var options = tool.Options;
        options.AdditionalProperties = new AdditionalPropertiesDictionary { [NamedEntityBackstopChatClient.AddedKey] = added };
        var client = new NamedEntityBackstopChatClient(inner, Names(Devourer));

        await client.GetResponseAsync(AfterToolResult(), options, TestContext.Current.CancellationToken);
        await client.GetResponseAsync(AfterToolResult(), options, TestContext.Current.CancellationToken);

        added.Should().HaveCount(2);
        added[0].Contents.OfType<FunctionCallContent>().Single().CallId.Should().Be(NamedEntityBackstopChatClient.CallId);
        added[1].Contents.OfType<FunctionResultContent>().Single().CallId.Should().Be(NamedEntityBackstopChatClient.CallId);
    }

    [Fact]
    public void Rule_and_lore_matches_are_skipped_and_the_top_remaining_tier_is_added()
    {
        NamedEntityBackstopChatClient.TopNamedIds([("phb14.rule.a", 1010), ("phb14.lore.z", 1009)]).Should().BeEmpty();
        NamedEntityBackstopChatClient.TopNamedIds([("phb14.rule.a", 1019), ("phb14.class.b", 19)]).Should().Equal("phb14.class.b");
        NamedEntityBackstopChatClient.TopNamedIds([("phb14.rule.a", 1010), ("mm14.monster.b", 1008), ("mpmm.monster.c", 1008), ("x.spell.d", 900)])
            .Should().Equal("mm14.monster.b", "mpmm.monster.c");
        NamedEntityBackstopChatClient.TopNamedIds([("mm14.monster.b", 1008), ("mpmm.monster.c", 1008), ("x.spell.d", 900)])
            .Should().Equal("mm14.monster.b", "mpmm.monster.c");
    }

    [Fact]
    public async Task The_chat_edition_decides_which_of_the_matches_is_added()
    {
        NamedMatch rule = new("phb14.rule.two-weapon-fighting", 1022, null);
        NamedMatch feat = new("phb24.feat.two-weapon-fighting", 1022, null);
        using var _ = new AssertionScope();
        foreach (var (name, question, matches, edition, expected) in new (string, string, NamedMatch[], DndVersion?, string?)[]
        {
            ("tied matches: the chat's edition wins", "What does X do?",
                [new("phb24.spell.x", 1, null), new("phb14.spell.x", 1, null)], DndVersion.Edition2014, "phb14.spell.x"),
            ("tied matches without an edition keep their order", "What does X do?",
                [new("phb24.spell.x", 1, null), new("phb14.spell.x", 1, null)], null, "phb24.spell.x"),
            ("a skipped rule of the chat edition stops the other edition's feat",
                "When does my modifier apply to the bonus attack?", [rule, feat], DndVersion.Edition2014, null),
            ("a match only in the other edition is still added", "What is Weapon Mastery?",
                [rule, new("phb24.feat.weapon-mastery", 1015, null)], DndVersion.Edition2014, "phb24.feat.weapon-mastery"),
            ("without a chat edition the feat is added", "Two-weapon fighting?",
                [rule, feat], null, "phb24.feat.two-weapon-fighting"),
        })
        {
            var inner = new Recorder();
            var tool = new Tool();
            var options = tool.Options;
            if (edition is { } chat)
                options.AdditionalProperties = new AdditionalPropertiesDictionary { [NamedEntityBackstopChatClient.EditionKey] = chat };

            await new NamedEntityBackstopChatClient(inner, Matches(matches))
                .GetResponseAsync(AfterToolResult(question), options, TestContext.Current.CancellationToken);

            var added = inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>()
                .Where(c => c.CallId == NamedEntityBackstopChatClient.CallId)
                .Select(c => c.Arguments!["id"]!.ToString());
            added.Should().Equal(expected is null ? [] : [expected], name);
            tool.Calls.Should().Be(expected is null ? 0 : 1, name);
        }
    }

    [Fact]
    public void EditionOfId_ResolvesTheBookEdition()
    {
        using var _ = new AssertionScope();
        foreach (var (id, expected) in new[]
        {
            ("mm14.monster.x", DndVersion.Edition2014), ("mm24.monster.x", DndVersion.Edition2024),
            ("phb14.spell.x", DndVersion.Edition2014), ("phb24.spell.x", DndVersion.Edition2024),
            ("dmg14.item.x", DndVersion.Edition2014), ("dmg24.item.x", DndVersion.Edition2024),
        })
            NamedEntityBackstopChatClient.EditionOfId(id).Should().Be(expected, $"id {id}");
    }

    [Fact]
    public void LoreQuestions_ReadsTheFixedPhraseList()
    {
        using var _ = new AssertionScope();
        foreach (var (question, expected) in new[]
        {
            ("What do doppelgangers want?", true),
            ("Where do Kuo-toa LIVE?", true),
            ("What is a mind flayer like?", true),
            ("Tell me about the beholder", true),
            ("What is the lore of the Drow?", true),
            ("History of Waterdeep", true),
            ("Their ecology and Behavior", true),
            ("Society and culture of gnolls", true),
            ("What is the doppelganger's AC?", false),
            ("How many hit points does a goblin have?", false),
            ("", false),
            ("the lore of the drow", true),
            ("the history of Waterdeep", true),
            ("drow culture", true),
            ("what is a beholder like", true),
            ("where do kobolds live", true),
            ("What is a very old red dragon like?", false),
            ("what is the stat block. Is it like a lich", false),
            ("where do I go? the kobolds live there", false),
            ("I want to explore the cave", false),
            ("folklore", false),
            ("prehistory", false),
            ("agriculture", false),
            ("deliver the message", false),
            ("is he alive", false),
            ("unlike a goblin", false),
            ("it is likely", false),
        })
            LoreQuestions.IsLoreQuestion(question).Should().Be(expected, $"question '{question}'");
    }

    [Fact]
    public async Task Backstop_LoreQuestion_AsksForTheLore()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var added = new List<ChatMessage>();
        var options = tool.Options;
        options.AdditionalProperties = new AdditionalPropertiesDictionary { [NamedEntityBackstopChatClient.AddedKey] = added };
        tool.Result = id => "{\"id\":\"" + id + "\",\"name\":\"Doppelganger\",\"sourceBook\":\"MM\",\"page\":82,"
            + "\"lore\":\"[Lore: Doppelganger, p.83]\\nThey mimic folk.\","
            + "\"loreSources\":[{\"name\":\"Doppelganger\",\"sourceBook\":\"MM\",\"page\":83}]}";

        await new NamedEntityBackstopChatClient(inner, Names("mm14.monster.doppelganger"))
            .GetResponseAsync(AfterToolResult("What do doppelgangers want?"), options, TestContext.Current.CancellationToken);

        tool.LastIncludeLore.Should().BeTrue();
        var call = inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>().Last();
        call.Arguments!["includeLore"].Should().Be(true);
        inner.Seen.SelectMany(m => m.Contents).OfType<FunctionResultContent>().Last().Result!.ToString()
            .Should().Contain("They mimic folk.");
        // The trace gets the same pair, and its lore page becomes a chip through loreSources.
        var result = added.SelectMany(m => m.Contents).OfType<FunctionResultContent>().Single().Result!.ToString()!;
        ChatSources.Pick("The doppelganger wants to mimic folk.",
            [new ToolCallTrace("get_entity", "{}", result, null)], ChatSources.DndBook)
            .Should().Contain(new ChatSource("MM", 83));
    }

    [Fact]
    public async Task Backstop_NonLoreQuestion_DoesNotAskForLore()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await new NamedEntityBackstopChatClient(inner, Names("mm14.monster.doppelganger"))
            .GetResponseAsync(AfterToolResult("What is the doppelganger's AC?"), tool.Options, TestContext.Current.CancellationToken);

        tool.LastIncludeLore.Should().BeFalse();
        inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>().Last()
            .Arguments!.Should().NotContainKey("includeLore");
    }
}