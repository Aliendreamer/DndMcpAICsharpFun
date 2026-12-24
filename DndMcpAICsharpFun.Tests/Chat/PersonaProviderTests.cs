using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class PersonaProviderTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    public PersonaProviderTests()
    {
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    private PersonaProvider CreateProvider(string? persona = null, string? dir = null)
    {
        var opts = Options.Create(new ChatPersonaOptions
        {
            Persona = persona ?? "companion",
            PersonasDirectory = dir ?? _tempDir,
        });
        return new PersonaProvider(opts);
    }

    [Fact]
    public void GetPersonaText_loads_the_configured_persona_file()
    {
        const string expected = "You are a dungeon master persona.";
        File.WriteAllText(Path.Combine(_tempDir, "dm.md"), expected);
        var provider = CreateProvider(persona: "dm");

        var text = provider.GetPersonaText();

        text.Should().Be(expected);
    }

    [Fact]
    public void GetPersonaText_falls_back_to_default_when_the_file_is_missing_or_empty()
    {
        // No "missing-persona.md" is written.
        File.WriteAllText(Path.Combine(_tempDir, "empty.md"), "   \n  ");

        CreateProvider(persona: "missing-persona").GetPersonaText().Should().Be(PersonaProvider.DefaultPersonaText);
        CreateProvider(persona: "empty").GetPersonaText().Should().Be(PersonaProvider.DefaultPersonaText);
    }
}
