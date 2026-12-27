using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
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

    private static string ShippedPersonas([System.Runtime.CompilerServices.CallerFilePath] string thisFile = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile)!, "..", "..", "Config", "personas"));

    [Fact]
    public void Put_together_for_DnD_the_persona_is_the_one_file_it_was_made_from()
    {
        var expected = File.ReadAllText(Path.Combine(ShippedPersonas(), "companion.md")).Trim();

        CreateProvider(dir: ShippedPersonas()).GetPersonaText(GameSystem.Dnd).Should().Be(expected);
    }

    [Fact]
    public void Put_together_for_Cosmere_the_persona_has_every_place_filled_and_nothing_of_DnD()
    {
        var text = CreateProvider(dir: ShippedPersonas()).GetPersonaText(GameSystem.Cosmere);

        text.Should().NotBe(PersonaProvider.DefaultTextOf(GameSystem.Cosmere), "the shipped files are read");
        text.Should().NotContain("{{").And.NotContain("D&D").And.NotContain("Dungeon Master");
        string[] dndTools =
        [
            "calculate_crafting", "build_encounter", "rate_encounter", "multiclass_prerequisites", "ask_rules",
            "search_entities", "ask_setting_lore", "search_dnd", "get_entity",
        ];
        foreach (var tool in dndTools)
            text.Should().NotContain($"`{tool}`");
    }

    [Fact]
    public void A_place_without_a_part_is_refused()
    {
        var folder = Directory.CreateDirectory(Path.Combine(_tempDir, "companion")).FullName;
        File.WriteAllText(Path.Combine(folder, "base.md"), "You help with {{game}} for {{people}}.");
        File.WriteAllText(Path.Combine(folder, "dnd.md"), "## game\n\nD&D");

        var act = () => CreateProvider().GetPersonaText(GameSystem.Dnd);

        act.Should().Throw<InvalidOperationException>().WithMessage("*people*");
    }

    private void Write(string persona, string file, string text)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_tempDir, persona)).FullName;
        File.WriteAllText(Path.Combine(folder, file), text);
    }

    [Fact]
    public void GetPersonaText_loads_the_configured_persona_file()
    {
        const string expected = "You are a dungeon master persona.";
        Write("dm", "base.md", expected);
        var provider = CreateProvider(persona: "dm");

        var text = provider.GetPersonaText(GameSystem.Dnd);

        text.Should().Be(expected);
    }

    [Fact]
    public void GetPersonaText_falls_back_to_default_when_the_file_is_missing_or_empty()
    {
        // Nothing is written for "missing-persona".
        Write("empty", "base.md", "   \n  ");

        CreateProvider(persona: "missing-persona").GetPersonaText(GameSystem.Dnd)
            .Should().Be(PersonaProvider.DefaultTextOf(GameSystem.Dnd));
        CreateProvider(persona: "empty").GetPersonaText(GameSystem.Cosmere)
            .Should().Be(PersonaProvider.DefaultTextOf(GameSystem.Cosmere));
    }
}
