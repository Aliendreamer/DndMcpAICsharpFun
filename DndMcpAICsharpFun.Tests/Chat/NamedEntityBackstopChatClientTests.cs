using AwesomeAssertions;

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

    [Fact]
    public async Task Backstop_HeadingMatch_AddsSection()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await new NamedEntityBackstopChatClient(inner, Matches(new NamedMatch("phb14.class.monk", 12, "flurry of blows")))
            .GetResponseAsync(AfterToolResult("How does Flurry of Blows work?"), tool.Options, TestContext.Current.CancellationToken);

        var call = inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>().Last();
        call.Arguments!["id"].Should().Be("phb14.class.monk");
        call.Arguments["section"].Should().Be("flurry of blows");
        tool.LastSection.Should().Be("flurry of blows");
    }

    [Fact]
    public async Task Backstop_NameMatch_AddsWholeEntry()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await new NamedEntityBackstopChatClient(inner, Names("phb14.class.monk"))
            .GetResponseAsync(AfterToolResult("Tell me about the Monk"), tool.Options, TestContext.Current.CancellationToken);

        var call = inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>().Last();
        call.Arguments!.Should().NotContainKey("section");
        tool.LastSection.Should().BeNull();
    }

    [Fact]
    public async Task Backstop_TwoEditionsHeadIt_ChatEditionWins()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var options = tool.Options;
        options.AdditionalProperties = new AdditionalPropertiesDictionary
        {
            [NamedEntityBackstopChatClient.EditionKey] = DndVersion.Edition2024,
        };

        await new NamedEntityBackstopChatClient(inner, Matches(
                new NamedMatch("phb14.class.monk", 12, "flurry of blows"),
                new NamedMatch("phb24.class.monk", 12, "flurry of blows")))
            .GetResponseAsync(AfterToolResult("How does Flurry of Blows work?"), options, TestContext.Current.CancellationToken);

        var call = inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>().Last();
        call.Arguments!["id"].Should().Be("phb24.class.monk");
        call.Arguments["section"].Should().Be("flurry of blows");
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
    public async Task A_named_entry_already_in_a_tool_result_adds_nothing()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var messages = AfterToolResult("Tell me about Lamordia", "{\"id\":\"vrgr.plane.lamordia\",\"name\":\"Lamordia\"}");

        await new NamedEntityBackstopChatClient(inner, Names("vrgr.plane.lamordia")).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
        tool.Calls.Should().Be(0);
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
    public async Task A_question_that_names_nothing_adds_nothing()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var messages = AfterToolResult("Do I get death saving throws?");

        await new NamedEntityBackstopChatClient(inner, Names()).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
        tool.Calls.Should().Be(0);
    }

    [Fact]
    public async Task Without_a_tool_result_last_nothing_is_added()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var lookups = 0;
        List<ChatMessage> messages = [new(ChatRole.System, "persona"), new(ChatRole.User, DevourQuestion)];

        await new NamedEntityBackstopChatClient(inner, (_, _) => { lookups++; return Task.FromResult<IReadOnlyList<NamedMatch>>([new NamedMatch(Devourer, 1, null)]); })
            .GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
        lookups.Should().Be(0);
    }

    [Fact]
    public async Task A_request_without_a_user_message_passes_unchanged()
    {
        var inner = new Recorder();
        var tool = new Tool();
        List<ChatMessage> messages = [new(ChatRole.Tool, [new FunctionResultContent("c1", "x")])];

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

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
    public async Task A_second_round_with_the_same_question_reuses_the_fetch()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var client = new NamedEntityBackstopChatClient(inner, Names(Devourer));

        await client.GetResponseAsync(AfterToolResult(), tool.Options, TestContext.Current.CancellationToken);
        AssertPairAdded(inner.Seen);
        await client.GetResponseAsync(AfterToolResult(), tool.Options, TestContext.Current.CancellationToken);
        AssertPairAdded(inner.Seen);

        tool.Calls.Should().Be(1);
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
    public async Task A_not_found_entry_adds_nothing()
    {
        var inner = new Recorder();
        var tool = new Tool { Result = id => $"Entity not found: {id}" };
        var messages = AfterToolResult();

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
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
    public async Task Without_get_entity_offered_nothing_is_added()
    {
        var inner = new Recorder();
        var messages = AfterToolResult();

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, new ChatOptions { Tools = [] }, TestContext.Current.CancellationToken);
        inner.Seen.Should().Equal(messages);

        await new NamedEntityBackstopChatClient(inner, Names(Devourer)).GetResponseAsync(messages, cancellationToken: TestContext.Current.CancellationToken);
        inner.Seen.Should().Equal(messages);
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
    public async Task TiedMatches_PreferChatEdition()
    {
        var inner = new Recorder();
        var tool = new Tool();
        var options = tool.Options;
        options.AdditionalProperties = new AdditionalPropertiesDictionary
        {
            [NamedEntityBackstopChatClient.EditionKey] = DndMcpAICsharpFun.Domain.DndVersion.Edition2014,
        };

        await new NamedEntityBackstopChatClient(inner, Names("phb24.spell.x", "phb14.spell.x"))
            .GetResponseAsync(AfterToolResult("What does X do?"), options, TestContext.Current.CancellationToken);

        inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>()
            .Last().Arguments!["id"].Should().Be("phb14.spell.x");
    }

    private static ChatOptions With2014(Tool tool)
    {
        var options = tool.Options;
        options.AdditionalProperties = new AdditionalPropertiesDictionary
        {
            [NamedEntityBackstopChatClient.EditionKey] = DndVersion.Edition2014,
        };
        return options;
    }

    [Fact]
    public async Task A_skipped_rule_of_the_chat_edition_stops_the_other_edition_feat_being_added()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await new NamedEntityBackstopChatClient(inner, Matches(
                new NamedMatch("phb14.rule.two-weapon-fighting", 1022, null),
                new NamedMatch("phb24.feat.two-weapon-fighting", 1022, null)))
            .GetResponseAsync(AfterToolResult("When does my modifier apply to the bonus attack?"), With2014(tool), TestContext.Current.CancellationToken);

        tool.Calls.Should().Be(0);
        inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>()
            .Should().NotContain(c => c.CallId == NamedEntityBackstopChatClient.CallId);
    }

    [Fact]
    public async Task An_other_edition_only_match_is_still_added()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await new NamedEntityBackstopChatClient(inner, Matches(
                new NamedMatch("phb14.rule.two-weapon-fighting", 1022, null),
                new NamedMatch("phb24.feat.weapon-mastery", 1015, null)))
            .GetResponseAsync(AfterToolResult("What is Weapon Mastery?"), With2014(tool), TestContext.Current.CancellationToken);

        inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>()
            .Last().Arguments!["id"].Should().Be("phb24.feat.weapon-mastery");
    }

    [Fact]
    public async Task Without_a_chat_edition_the_feat_is_added_as_before()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await new NamedEntityBackstopChatClient(inner, Matches(
                new NamedMatch("phb14.rule.two-weapon-fighting", 1022, null),
                new NamedMatch("phb24.feat.two-weapon-fighting", 1022, null)))
            .GetResponseAsync(AfterToolResult("Two-weapon fighting?"), tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>()
            .Last().Arguments!["id"].Should().Be("phb24.feat.two-weapon-fighting");
    }

    [Theory]
    [InlineData("mm14.monster.x", DndVersion.Edition2014)]
    [InlineData("mm24.monster.x", DndVersion.Edition2024)]
    [InlineData("phb14.spell.x", DndVersion.Edition2014)]
    [InlineData("phb24.spell.x", DndVersion.Edition2024)]
    [InlineData("dmg14.item.x", DndVersion.Edition2014)]
    [InlineData("dmg24.item.x", DndVersion.Edition2024)]
    public void EditionOfId_ResolvesTheBookEdition(string id, DndVersion expected) =>
        NamedEntityBackstopChatClient.EditionOfId(id).Should().Be(expected);

    [Fact]
    public void PreferEdition_PutsTheChatEditionsMonsterManualFirst()
    {
        NamedEntityBackstopChatClient.PreferEdition(["mm14.monster.x", "mm24.monster.x"], DndVersion.Edition2024)
            .Should().Equal("mm24.monster.x", "mm14.monster.x");
        NamedEntityBackstopChatClient.PreferEdition(["mm24.monster.x", "mm14.monster.x"], DndVersion.Edition2014)
            .Should().Equal("mm14.monster.x", "mm24.monster.x");
    }

    [Fact]
    public async Task TiedMatches_WithoutEdition_KeepOrder()
    {
        var inner = new Recorder();
        var tool = new Tool();

        await new NamedEntityBackstopChatClient(inner, Names("phb24.spell.x", "phb14.spell.x"))
            .GetResponseAsync(AfterToolResult("What does X do?"), tool.Options, TestContext.Current.CancellationToken);

        inner.Seen.SelectMany(m => m.Contents).OfType<FunctionCallContent>()
            .Last().Arguments!["id"].Should().Be("phb24.spell.x");
    }

    [Theory]
    [InlineData("What do doppelgangers want?", true)]
    [InlineData("Where do Kuo-toa LIVE?", true)]
    [InlineData("What is a mind flayer like?", true)]
    [InlineData("Tell me about the beholder", true)]
    [InlineData("What is the lore of the Drow?", true)]
    [InlineData("History of Waterdeep", true)]
    [InlineData("Their ecology and Behavior", true)]
    [InlineData("Society and culture of gnolls", true)]
    [InlineData("What is the doppelganger's AC?", false)]
    [InlineData("How many hit points does a goblin have?", false)]
    [InlineData("", false)]
    [InlineData("the lore of the drow", true)]
    [InlineData("the history of Waterdeep", true)]
    [InlineData("drow culture", true)]
    [InlineData("what is a beholder like", true)]
    [InlineData("where do kobolds live", true)]
    [InlineData("What is a very old red dragon like?", false)]
    [InlineData("what is the stat block. Is it like a lich", false)]
    [InlineData("where do I go? the kobolds live there", false)]
    [InlineData("I want to explore the cave", false)]
    [InlineData("folklore", false)]
    [InlineData("prehistory", false)]
    [InlineData("agriculture", false)]
    [InlineData("deliver the message", false)]
    [InlineData("is he alive", false)]
    [InlineData("unlike a goblin", false)]
    [InlineData("it is likely", false)]
    public void LoreQuestions_ReadsTheFixedPhraseList(string question, bool expected) =>
        LoreQuestions.IsLoreQuestion(question).Should().Be(expected);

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
            [new ToolCallTrace("get_entity", "{}", result, null)])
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