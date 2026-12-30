using System.Text.RegularExpressions;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

/// <summary>The rules against the real books. A message names a place by its number, never by the book's words.</summary>
public sealed partial class HeroBooksTests
{
    [Theory]
    [InlineData(CosmereWorld.Stormlight)]
    [InlineData(CosmereWorld.Mistborn)]
    public void Every_rule_quotes_a_sentence_of_its_entry(CosmereWorld world)
    {
        var rules = RealHeroBooks.Rules(world);
        var records = RealHeroBooks.Records(world.CoreBooks()[0]).ToDictionary(r => r.Id);
        List<Proof> proofs =
        [
            .. rules.Ideals, .. rules.Creation.Proofs, .. rules.Ancestries.SelectMany(a => a.Proofs), .. rules.Paths.SelectMany(p => p.Proofs),
            .. rules.Numbers.Select(n => n.Proof), .. rules.Steps.SelectMany(s => s.Rows.Select(r => new Proof(s.Record, r.Says))),
            .. rules.Effects.SelectMany(e => e.Records.Select(r => new Proof(r.Split('#')[0], e.Says))),
            .. rules.Play.Proofs, .. rules.Play.Opportunities.Concat(rules.Play.Complications).Select(s => s.Proof),
            .. rules.Play.Injuries.Rows.Select(r => r.Proof), .. rules.Play.Injuries.Effects.Select(e => e.Proof),
            .. rules.Fight.Threat.Select(t => t.Proof), .. rules.Fight.Difficulties.Select(d => d.Proof),
            .. rules.Fight.Proofs, .. rules.Fight.Attacks.Types.Select(t => t.Proof), .. rules.Fight.Attacks.Unarmed.Select(u => u.Proof),
            .. rules.Scenes.Resist.Select(r => r.Proof), .. rules.Scenes.Thresholds.Select(t => t.Proof),
        ];
        rules.Play.Opportunities.Should().Contain(o => o.Id == rules.Fight.Attacks.CriticalHit);
        records.Values.Should().Contain(r => r.Kind == HeroRecords.Skill && r.Name == rules.Fight.Attacks.UnarmedSkill);
        rules.Fight.Attacks.Unarmed.Select(u => u.Strength).Should().BeInAscendingOrder().And.StartWith(0);

        var asked = records.Values.Where(r => r.Kind == HeroRecords.Talent)
            .SelectMany(t => t.Fields.GetProperty("prerequisites").GetProperty("other").EnumerateArray()).Select(o => o.GetString()).ToHashSet();
        rules.Conditions.Should().OnlyContain(c => asked.Contains(c.Says));

        proofs.Should().NotBeEmpty();
        proofs.Select((p, i) => (p, i))
            .Where(x => x.p.Says.Length == 0 || !records.TryGetValue(x.p.Record, out var entry)
                                             || !Flat(entry.Text + " " + entry.Fields.GetRawText()).Contains(Flat(x.p.Says)))
            .Select(x => x.i).Should().BeEmpty("each of these proofs has to stand in its entry");
        rules.Play.Injuries.Effects.Select(e => e.Condition).OfType<string>().Append(rules.Play.Exhausted)
            .Where(c => !records.TryGetValue(c, out var condition) || condition.Kind != "condition").Should().HaveCount(0);
        rules.Play.PlotDie.Should().HaveCount(6);
        Enumerable.Range(1, rules.Play.Injuries.EffectDie)
            .Where(face => rules.Play.Injuries.Effects.Count(e => e.From <= face && face <= e.To) != 1).Should().BeEmpty("each face has one effect");
        rules.Play.Injuries.Rows.Select(r => r.From ?? int.MinValue).Should().BeInAscendingOrder().And.OnlyHaveUniqueItems();
        rules.Paths.Select(p => p.KeyTalent).Concat(rules.Ancestries.SelectMany(a => a.Talents)).Where(t => !records.ContainsKey(t))
            .Should().HaveCount(0);
    }

    [Theory]
    [InlineData(CosmereWorld.Stormlight)]
    [InlineData(CosmereWorld.Mistborn)]
    public void Every_condition_of_a_talent_is_understood(CosmereWorld world)
    {
        var book = RealHeroBooks.Rulebook(world);
        var byGm = book.Rules.Conditions.Where(c => c.ByGm).Select(c => c.Says).ToHashSet();
        var trees = book.Rules.Paths.SelectMany(p => p.Trees).Concat(book.Rules.Ancestries.Select(a => a.Tree).OfType<string>())
            .Concat(book.Rules.Effects.SelectMany(e => e.Powers ?? []).SelectMany(p => p.Of)).ToHashSet();
        var talents = book.Records.Values.Where(r => r.Kind == HeroRecords.Talent).Select((t, i) => (t, i)).ToList();
        var rules = new TalentRules(new CosmereSheet(), book);

        using var scope = new AssertionScope();
        talents.Should().NotBeEmpty();
        talents.Where(x => !trees.Contains(x.t.Tree())).Select(x => x.i).Should().BeEmpty("something opens each talent's tree");
        talents.Where(x => rules.Judge(x.t).AskGm.Any(q => !byGm.Contains(q))).Select(x => x.i).Should().BeEmpty("each link names a talent");
    }

    [Theory]
    [InlineData("bridge-nine-heroes", 1)] // a talent's second expertise isn't printed
    [InlineData("speak-the-words-heroes", 2)] // a starting kit's expertise, and a path's first rank that isn't printed
    public void The_books_own_heroes_spend_what_the_book_gives(string slug, int differences)
    {
        var book = RealHeroBooks.Rulebook(CosmereWorld.Stormlight);

        RealHeroBooks.Records(slug).Where(r => r.Kind == HeroRecords.ReadyMade)
            .Select(r => SheetCheck.Of(ReadyMadeHeroes.Read(r, book).Sheet, book))
            .SelectMany((a, i) => a.Problems.Concat(a.Open).Select(text => (i, text)))
            .Should().HaveCount(differences);
    }

    [Theory]
    [InlineData("bridge-nine-heroes", 8)]
    [InlineData("speak-the-words-heroes", 0)]
    public void The_books_own_heroes_come_out_with_their_printed_numbers(string slug, int misprints)
    {
        var book = RealHeroBooks.Rulebook(CosmereWorld.Stormlight);
        var heroes = RealHeroBooks.Records(slug).Where(r => r.Kind == HeroRecords.ReadyMade).ToList();
        var questions = RealHeroBooks.AsRead(slug).ToDictionary(r => r.Id, r => r.Questions);
        var skipped = 0;

        using var scope = new AssertionScope();
        heroes.Should().HaveCount(6);
        foreach (var (hero, i) in heroes.Select((h, i) => (h, i)))
        {
            var made = ReadyMadeHeroes.Read(hero, book);
            var worked = CosmereSheetRules.Work(made.Sheet, book);
            void Is(CosmereNumber number, string printed) =>
                worked.Numbers[number].Amount.Should().Be(int.Parse(Digits().Match(printed.Replace(",", "")).Value), "{0} of hero {1}", number, i);
            string Printed(string field) => hero.Fields.GetProperty(field).ToString();

            Is(CosmereNumber.Health, Printed("health"));
            Is(CosmereNumber.Focus, Printed("focus"));
            Is(CosmereNumber.Investiture, Printed("investiture"));
            Is(CosmereNumber.Deflect, Printed("deflect"));
            Is(CosmereNumber.Movement, Printed("movement"));
            Is(CosmereNumber.Senses, Printed("sensesRange"));
            Is(CosmereNumber.Lifting, Printed("liftingCapacity"));
            var defenses = hero.Fields.GetProperty("defenses");
            Is(CosmereNumber.PhysicalDefense, defenses.GetProperty("physical").ToString());
            Is(CosmereNumber.CognitiveDefense, defenses.GetProperty("cognitive").ToString());
            Is(CosmereNumber.SpiritualDefense, defenses.GetProperty("spiritual").ToString());
            worked.Numbers[CosmereNumber.RecoveryDie].Text.Should().Be(Printed("recoveryDie"), "of hero {0}", i);

            foreach (var line in hero.Fields.GetProperty("skills").EnumerateArray().Select(s => s.GetString()!))
            {
                var printed = SkillLine().Match(line);
                var skill = worked.Skills.Single(s => s.Name == printed.Groups[1].Value);
                // The page contradicts itself there, and the reading of the book already asked about it.
                if (questions[hero.Id].Any(q => q.Check == "stat-block" && q.Detail.StartsWith(skill.Name + " is "))) skipped++;
                else skill.Modifier.Should().Be(int.Parse(printed.Groups[2].Value), "a skill of hero {0}", i);
            }

            made.Unread.Should().HaveCount(0, "hero {0} is read whole", i);
        }

        skipped.Should().Be(misprints);
    }

    private static string Flat(string text) => Spaces().Replace(text.Replace("◆", "").Replace("\\n", " "), " ");

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();

    [GeneratedRegex(@"\d+")]
    private static partial Regex Digits();

    [GeneratedRegex(@"^(.+?) (\d+)")]
    private static partial Regex SkillLine();
}