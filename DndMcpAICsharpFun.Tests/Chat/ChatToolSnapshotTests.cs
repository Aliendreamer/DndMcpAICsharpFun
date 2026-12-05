using System.Runtime.CompilerServices;
using System.Text;

using DndMcpAICsharpFun.Tests.TestDoubles;

using FluentAssertions;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

/// <summary>
/// Pins the tool list the chat offers the model (name, description, JSON schema of every tool, in order)
/// so moving the tools between classes cannot change what the model sees. Set UPDATE_CHAT_TOOL_SNAPSHOT=1
/// to rewrite the snapshot files on purpose.
/// </summary>
public sealed class ChatToolSnapshotTests
{
    private static string SnapshotPath(string name, [CallerFilePath] string thisFile = "") =>
        Path.Combine(Path.GetDirectoryName(thisFile)!, "Snapshots", $"chat-tools.{name}.txt");

    private static AIFunction Lookup(string name) =>
        AIFunctionFactory.Create((string query) => query, name, $"Lookup tool {name}.");

    private static async Task<string> CaptureAsync(long? userId, bool allowWebSearch)
    {
        var client = new FakeChatClient();
        using var tests = new DndChatServiceTests();
        var svc = tests.CreateService(
            client,
            tools: [Lookup("search_dnd"), Lookup("search_entities"), Lookup("list_entities"),
                Lookup("get_entity"), Lookup("search_lore"), Lookup("search_web")]);

        await svc.RunTurnAsync(
            [new ChatMessage(ChatRole.User, "Tell me about the Fireball spell.")],
            userId, allowWebSearch, CancellationToken.None);

        var sb = new StringBuilder();
        foreach (var tool in client.LastOptions!.Tools!.OfType<AIFunction>())
        {
            sb.Append("## ").AppendLine(tool.Name);
            sb.AppendLine(tool.Description);
            sb.AppendLine(tool.JsonSchema.ToString());
            sb.AppendLine();
        }
        return sb.ToString();
    }

    [Theory]
    [InlineData("user-web-on", 7L, true)]
    [InlineData("user-web-off", 7L, false)]
    [InlineData("anonymous-web-on", null, true)]
    public async Task ChatToolList_MatchesSnapshot(string name, long? userId, bool web)
    {
        var actual = (await CaptureAsync(userId, web)).ReplaceLineEndings("\n");
        var path = SnapshotPath(name);

        if (Environment.GetEnvironmentVariable("UPDATE_CHAT_TOOL_SNAPSHOT") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, actual, TestContext.Current.CancellationToken);
        }

        File.Exists(path).Should().BeTrue($"snapshot {path} must exist");
        actual.Should().Be((await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)).ReplaceLineEndings("\n"));
    }
}
