using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Entities.Retrieval;

public sealed class NamedRulesTests
{
    private static readonly string Filler = new('x', 200);

    private static EntitySearchHit Hit(string id, string name, EntityType type, string text, string book = "PHB") =>
        new(new EntityEnvelope(id, type, name, book, "Edition2014",
            null, new FirstAppearance(book, "Edition2014"), [], [], text, default), 0f, id);

    private static NamedEntityLookup Lookup()
    {
        List<EntitySearchHit> hits =
        [
            Hit("phb14.rule.concentration", "Concentration", EntityType.Rule, $"Concentration. Taking damage. {Filler}"),
            Hit("xphb.rule.concentration", "Concentration", EntityType.Rule, $"Concentration. Damage. {Filler}", "XPHB"),
            Hit("phb14.rule.grappling", "Grappling", EntityType.Rule, $"When you want to grab a creature. {Filler}"),
            Hit("phb14.condition.grappled", "Grappled", EntityType.Condition, "A grappled creature's speed becomes 0."),
            Hit("xphb.condition.prone-condition", "Prone [Condition]", EntityType.Condition, "You have Disadvantage.", "XPHB"),
            Hit("phb14.rule.inspiration", "Inspiration", EntityType.Rule, $"A rule the DM can use. {Filler}"),
            Hit("phb14.rule.attack", "Attack", EntityType.Rule, $"The most common action. {Filler}"),
            Hit("phb14.rule.constitution", "Constitution", EntityType.Rule, "Measuring endurance."),
            Hit("phb14.rule.multiclassing", "Multiclassing", EntityType.Rule, new string('x', 9000)),
            Hit("phb14.rule.darkvision", "Darkvision", EntityType.Rule, $"Many creatures have it. {Filler}"),
            Hit("phb14.spell.darkvision", "Darkvision", EntityType.Spell, "You touch a willing creature."),
            Hit("phb14.spell.haste", "Haste", EntityType.Spell, "Duration: Concentration, up to 1 minute."),
            Hit("phb14.class.bard", "Bard", EntityType.Class, "Bard.\nBardic Inspiration. You can inspire others."),
            Hit("dmg14.rule.fear", "Fear", EntityType.Rule, $"Fear. {Filler}", "DMG"),
        ];
        // "attack" is a word of the book, not a rule a question picks out.
        hits.AddRange(Enumerable.Range(0, 20).Select(i =>
            Hit($"phb14.rule.other-{i}", $"Other Rule Number {i}", EntityType.Rule, $"You attack. {Filler}")));

        var store = Substitute.For<IEntityVectorStore>();
        store.ScrollAllAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IReadOnlyList<EntitySearchHit>>(hits));
        return new NamedEntityLookup(store, NullLogger<NamedEntityLookup>.Instance, TimeProvider.System);
    }

    [Fact]
    public async Task The_question_names_a_rule_in_any_form_of_its_word()
    {
        (string Question, DndVersion Edition, string? Id)[] rows =
        [
            ("My wizard is concentrating on Haste and takes 34 damage.", DndVersion.Edition2014, "phb14.rule.concentration"),
            ("My wizard is concentrating on Haste and takes 34 damage.", DndVersion.Edition2024, "xphb.rule.concentration"),
            ("Can I cast haste while I am grappled?", DndVersion.Edition2014, "phb14.condition.grappled"),
            ("The goblin is prone, do I hit it?", DndVersion.Edition2024, "xphb.condition.prone-condition"),
            // Ordinary wording, a word's meaning, a section too long, a rule of another book.
            ("How do I attack with a longsword?", DndVersion.Edition2014, null),
            ("What does Constitution do?", DndVersion.Edition2014, null),
            ("How does multiclassing work?", DndVersion.Edition2014, null),
            ("Does fear end the spell?", DndVersion.Edition2014, null),
            // The word belongs to the name of a thing.
            ("How big is a Bardic Inspiration die?", DndVersion.Edition2014, null),
            ("How long does darkvision last?", DndVersion.Edition2014, null),
        ];
        var lookup = Lookup();

        using var _ = new AssertionScope();
        foreach (var (question, edition, id) in rows)
            (await lookup.RuleIdAsync(question, edition, TestContext.Current.CancellationToken)).Should().Be(id, $"that is asked in \"{question}\"");
    }
}