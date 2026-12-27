using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

/// <summary>
/// Pins the whole of what a D&amp;D turn sends to the model: every request's messages (the real persona, the notes and
/// the app's own lookups), the offered tools in order and the request's option keys. Set
/// UPDATE_CHAT_TURN_SNAPSHOT=1 to rewrite the snapshot files on purpose.
/// </summary>
public sealed class ChatTurnRecordingTests
{
    private static string RepositoryPath(string[] parts, [CallerFilePath] string thisFile = "") =>
        Path.GetFullPath(Path.Combine([Path.GetDirectoryName(thisFile)!, "..", "..", .. parts]));

    private static string SnapshotPath(string name, [CallerFilePath] string thisFile = "") =>
        Path.Combine(Path.GetDirectoryName(thisFile)!, "Snapshots", $"chat-turn.{name}.txt");

    private const string WhichBook =
        "Shadar-kai is in Mordenkainen's Tome of Foes and Mordenkainen Presents: Monsters of the Multiverse, and the versions differ. Which one do you want?";

    private sealed class ShadarKaiBooks : IBookVersions
    {
        public Task<IReadOnlyList<EntityVersion>> FindAsync(string question, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<EntityVersion>>(
            [
                new EntityVersion("mtf.race.shadar-kai", "Shadar-kai", "MTF"),
                new EntityVersion("mpmm.race.shadar-kai", "Shadar-kai", "MPMM"),
            ]);
    }

    /// <summary>Writes down every request; answers with the queued responses.</summary>
    private sealed class RecordingClient(params ChatResponse[] responses) : IChatClient
    {
        private readonly Queue<ChatResponse> _responses = new(responses);

        public StringBuilder Requests { get; } = new();

        private int _count;

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Requests.Append("=== request ").Append(++_count).Append('\n');
            foreach (var message in messages)
            {
                Requests.Append("--- ").Append(message.Role.Value).Append('\n');
                foreach (var content in message.Contents)
                    Requests.Append(Describe(content)).Append('\n');
            }

            Requests.Append("--- tools\n");
            foreach (var tool in options?.Tools ?? [])
                Requests.Append(tool.Name).Append('\n');
            Requests.Append("--- option keys\n");
            foreach (var key in (options?.AdditionalProperties?.Keys ?? []).Order(StringComparer.Ordinal))
                Requests.Append(key).Append('\n');
            return Task.FromResult(_responses.Dequeue());
        }

        private static string Describe(AIContent content) => content switch
        {
            TextContent text => text.Text,
            FunctionCallContent call => $"[call {call.CallId} {call.Name} {JsonSerializer.Serialize(call.Arguments)}]",
            FunctionResultContent result => $"[result {result.CallId} {JsonSerializer.Serialize(result.Result)}]",
            _ => $"[{content.GetType().Name}]",
        };

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose() { }
    }

    private static ChatResponse Answer(string text) => new(new ChatMessage(ChatRole.Assistant, text));

    private static ChatResponse Grounded(string text) => new(
    [
        new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("c1", "search_dnd")]),
        new ChatMessage(ChatRole.Tool, [new FunctionResultContent("c1", "found")]),
        new ChatMessage(ChatRole.Assistant, text),
    ]);

    private static AIFunction Lookup(string name) =>
        AIFunctionFactory.Create((string query) => $"{name} found: {query}", name, $"Lookup tool {name}.");

    private static async Task<string> CaptureAsync(
        RecordingClient client, IReadOnlyList<ChatMessage> conversation, string? notes = null, int coveredMessages = 0,
        IBookVersions? books = null)
    {
        using var tests = new DndChatServiceTests();
        var personas = new PersonaProvider(Options.Create(
            new ChatPersonaOptions { PersonasDirectory = RepositoryPath(["Config", "personas"]) }));
        var svc = tests.CreateService(
            new TestDoubles.FakeChatClient(),
            tools: [Lookup("search_dnd"), Lookup("search_entities"), Lookup("list_entities"),
                Lookup("get_entity"), Lookup("search_lore"), Lookup("search_web")],
            personaProvider: personas,
            queryRouter: DndChatServiceTests.BuildQueryRouter(enabled: true),
            clientOverride: client,
            bookVersions: books);

        await svc.RunTurnAsync(conversation, 7, false, CancellationToken.None, notes, coveredMessages);

        // The persona is encrypted in this public repository: a recording keeps its fingerprint, never its text.
        var persona = personas.GetPersonaText(GameSystem.Dnd);
        var fingerprint = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(persona)));
        return client.Requests.ToString().ReplaceLineEndings("\n").Replace(persona, $"[persona {fingerprint}]", StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_DnD_turn_sends_what_was_recorded()
    {
        ChatMessage User(string text) => new(ChatRole.User, text);
        ChatMessage Assistant(string text) => new(ChatRole.Assistant, text);

        var recorded = new (string Name, string Actual)[]
        {
            ("plain-question", await CaptureAsync(
                new RecordingClient(Grounded("It deals fire damage.")),
                // "my" makes the router narrow the tools.
                [User("What does my breath weapon do?")])),
            ("follow-up-with-notes", await CaptureAsync(
                new RecordingClient(Grounded("8d6, and more in a higher slot.")),
                [User("m1"), Assistant("m2"), User("How much damage does fireball deal?"), Assistant("8d6."),
                    User("And at 5th level?")],
                notes: "Pip is level 5", coveredMessages: 2)),
            ("which-book-answered", await CaptureAsync(
                new RecordingClient(Grounded("They get these traits.")),
                [User("What traits do shadar-kai have?"), Assistant(WhichBook), User("Tome of Foes")],
                books: new ShadarKaiBooks())),
            ("looked-up-by-the-app", await CaptureAsync(
                new RecordingClient(Answer("I guess 8."), Answer("DC 10.")),
                [User("What DC is the concentration save?")])),
        };

        var update = Environment.GetEnvironmentVariable("UPDATE_CHAT_TURN_SNAPSHOT") == "1";
        using var _ = new AssertionScope();
        foreach (var (name, actual) in recorded)
        {
            var path = SnapshotPath(name);
            if (update)
                await File.WriteAllTextAsync(path, actual, TestContext.Current.CancellationToken);

            File.Exists(path).Should().BeTrue($"snapshot {path} must exist");
            if (File.Exists(path))
                actual.Should().Be(
                    (await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)).ReplaceLineEndings("\n"), name);
        }
    }
}