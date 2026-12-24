using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;

namespace DndMcpAICsharpFun.Tests.Programmatic;

/// <summary>
/// Fixtures are excerpts of the real books/canonical files (mm14, mm24, phb14, mtf), kept in their real relative order:
/// monster stat blocks first, then the Lore block in page order. Lore text and stat fields are shortened.
/// </summary>
public class LoreLinkerTests
{
    private static readonly DateTimeOffset At = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static List<EntityEnvelope> Load(string book)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Programmatic", "Fixtures", "lore", $"{book}.json");
        return JsonSerializer.Deserialize<List<EntityEnvelope>>(File.ReadAllText(path), CanonicalJson.WriteOptions)!;
    }

    private static EntityEnvelope Get(IReadOnlyList<EntityEnvelope> all, string id) => all.Single(e => e.Id == id);

    private static JsonElement J(string json) => JsonDocument.Parse(json).RootElement.Clone();

    [Fact]
    public void Doppelganger_links_its_lore()
    {
        var linked = LoreLinker.Link(Load("mm14"));
        var d = Get(linked, "mm14.monster.doppelganger");
        d.RelatedLore.Should().Equal("mm14.lore.doppelganger");
        d.Checks.Should().NotContain(c => c.Name == LoreLinker.ByPageCheck);
    }

    [Fact]
    public void Black_dragon_family_links_all_ages()
    {
        // Real structure: the stat blocks are on pp.88-89 and the "Black Dragon" lore on p.90, after them.
        var linked = LoreLinker.Link(Load("mm14"));
        foreach (var id in new[] { "ancient-black-dragon", "adult-black-dragon", "young-black-dragon", "black-dragon-wyrmling" })
            Get(linked, $"mm14.monster.{id}").RelatedLore.Should()
                .Equal(["mm14.lore.black-dragon"], id);
    }

    [Fact]
    public void Blue_dragons_do_not_get_black_lore()
    {
        var blue = Get(LoreLinker.Link(Load("mm14")), "mm14.monster.ancient-blue-dragon");
        blue.RelatedLore.Should().Equal("mm14.lore.blue-dragon");
    }

    [Fact]
    public void Demon_family_links()
    {
        var linked = LoreLinker.Link(Load("mm14"));
        // "Demons" (p.51) is the family lore of a fiend tagged demon; "Balor"/"Vrock" are their own lore.
        Get(linked, "mm14.monster.vrock").RelatedLore.Should().Equal("mm14.lore.demons", "mm14.lore.vrock");
        Get(linked, "mm14.monster.balor").RelatedLore.Should().Equal("mm14.lore.demons", "mm14.lore.balor");
        // A devil gets the "Devils" section, not "Demons", and the Demons section ends at the next family-level lore.
        Get(linked, "mm14.monster.barbed-devil").RelatedLore.Should().Equal("mm14.lore.devils");
    }

    [Fact]
    public void Follow_on_subsections_link_on_same_page()
    {
        var linked = LoreLinker.Link(Load("mm14"));
        var tyrant = Get(linked, "mm14.monster.death-tyrant");
        tyrant.RelatedLore.Should().Equal("mm14.lore.death-tyrant", "mm14.lore.a-death-tyrant-s-lair");
        tyrant.Checks.Should().NotContain(c => c.Name == LoreLinker.ByPageCheck);

    }

    [Fact]
    public void NonMonster_same_page_followon_needs_shared_word()
    {
        // Real phb14: "Short and Stout" (p.19) follows "Dwarf" on the same page but shares no word with the race name.
        Get(LoreLinker.Link(Load("phb14")), "phb14.race.dwarf").RelatedLore.Should().Equal("phb14.lore.dwarf");
        // Real egw: the Aarakocra subsections share the word, so they follow on the same page.
        Get(LoreLinker.Link(Load("egw")), "egw.race.aarakocra").RelatedLore.Should().Equal(
            "egw.lore.aarakocra", "egw.lore.aarakocra-in-the-dwendalian-empire", "egw.lore.aarakocra-on-the-menagerie-coast",
            "egw.lore.aarakocra-in-xhorhas", "egw.lore.aarakocra-names");
        // A monster keeps its same-page subsections without a shared word (the beholder's lair here).
        Get(LoreLinker.Link(Load("mm14")), "mm14.monster.beholder").RelatedLore.Should().Contain("mm14.lore.a-beholder-s-lair");
    }

    [Fact]
    public void Cap_keeps_direct_links_before_followons()
    {
        static EntityEnvelope Make(string id, EntityType type, string name, int page) =>
            Get(Load("phb14"), "phb14.feat.alert") with { Id = id, Type = type, Name = name, Page = page };
        var book = new List<EntityEnvelope> { Make("t.monster.zog", EntityType.Monster, "Zog", 20), Make("t.lore.zog", EntityType.Lore, "Zog", 5) };
        for (var n = 1; n <= 6; n++) book.Add(Make($"t.lore.sub{n}", EntityType.Lore, $"Section {n}", 5));
        book.Add(Make("t.lore.zog2", EntityType.Lore, "Zog", 30)); // a later exact-name lore must survive the cap
        var zog = Get(LoreLinker.Link(book), "t.monster.zog");
        zog.RelatedLore.Should().Equal("t.lore.zog", "t.lore.sub1", "t.lore.sub2", "t.lore.sub3", "t.lore.sub4", "t.lore.zog2");
    }

    [Fact]
    public void Rejected_relatedLore_override_keeps_page_only_flag()
    {
        var o = new EntityOverrides([new FieldOverride("mm14.monster.beholder", "relatedLore", J("\"bad\""), null, "oops", At, true)], []);
        var plain = Get(OverrideMerger.Apply(Load("mm14"), EntityOverrides.Empty).Entities, "mm14.monster.beholder");
        var r = Get(OverrideMerger.Apply(Load("mm14"), o).Entities, "mm14.monster.beholder");
        r.RelatedLore.Should().Equal(plain.RelatedLore);
        r.Checks.Should().Contain(c => c.Name == OverrideMerger.UnappliedCheck)
            .And.Contain(c => c.Name == LoreLinker.ByPageCheck);
        r.Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    [Fact]
    public void Crossed_page_names_are_not_repeated_in_the_check()
    {
        var reason = Get(LoreLinker.Link(Load("mm14")), "mm14.monster.beholder").Checks.Single(c => c.Name == LoreLinker.ByPageCheck).Reason;
        reason.Split("Lair Actions").Length.Should().Be(2);
    }

    [Fact]
    public void Follow_on_crossing_page_flags_check()
    {
        var beholder = Get(LoreLinker.Link(Load("mm14")), "mm14.monster.beholder");
        // p.27 "Beholders" and "A Beholder's Lair"; "Lair Actions" and "Regional Effects" continue on p.28; "Death Tyrant"
        // (p.28) belongs to the entity of that name and ends the walk.
        beholder.RelatedLore.Should().Equal(
            "mm14.lore.beholders", "mm14.lore.a-beholder-s-lair",
            "mm14.lore.a-beholder-s-lair-lair-actions", "mm14.lore.a-beholder-s-lair-regional-effects");
        var check = beholder.Checks.Should().ContainSingle(c => c.Name == LoreLinker.ByPageCheck).Subject;
        check.Passed.Should().BeFalse();
        check.Reason.Should().Contain("Lair Actions (p.28)");
    }

    [Fact]
    public void Follow_on_does_not_run_into_unrelated_lore_on_the_next_page()
    {
        // "Dracolich" (p.84) directly follows "Doppelganger" (p.83) but is another creature's section.
        var linked = LoreLinker.Link(Load("mm14"));
        Get(linked, "mm14.monster.doppelganger").RelatedLore.Should().NotContain("mm14.lore.dracolich");
        // "Clans and Kingdoms" (p.20) follows the Dwarf subsections (p.19) with nothing in common.
        Get(LoreLinker.Link(Load("phb14")), "phb14.race.dwarf").RelatedLore.Should().NotContain("phb14.lore.clans-and-kingdoms");
    }

    [Fact]
    public void Feat_containing_lore_name_does_not_link()
    {
        // Real phb14: lore "Heavy Armor" (p.146) and the equipment sections after it must not attach to the feat.
        var linked = LoreLinker.Link(Load("phb14"));
        Get(linked, "phb14.feat.heavy-armor-master").RelatedLore.Should().BeEmpty();
        Get(linked, "phb14.lore.heavy-armor").RelatedLore.Should().BeNull();
    }

    [Fact]
    public void Follow_on_capped_at_6()
    {
        static EntityEnvelope Make(string id, EntityType type, string name, int page) =>
            Get(Load("phb14"), "phb14.feat.alert") with { Id = id, Type = type, Name = name, Page = page };
        var book = new List<EntityEnvelope> { Make("t.monster.zog", EntityType.Monster, "Zog", 20), Make("t.lore.zog", EntityType.Lore, "Zog", 5) };
        for (var n = 1; n <= 9; n++) book.Add(Make($"t.lore.sub{n}", EntityType.Lore, $"Section {n}", 5));
        var zog = Get(LoreLinker.Link(book), "t.monster.zog");
        zog.RelatedLore.Should().Equal("t.lore.zog", "t.lore.sub1", "t.lore.sub2", "t.lore.sub3", "t.lore.sub4", "t.lore.sub5");
    }

    [Fact]
    public void Declined_lore_never_linked()
    {
        var mm14 = Load("mm14");
        // Real data: the OCR-garbled "Adult Gold Draon" lore (p.115) is declined and sits inside the gold dragon walk.
        Get(mm14, "mm14.lore.adult-gold-draon").Disposition.Should().Be(EntityDisposition.Declined);
        LoreLinker.Link(mm14).SelectMany(e => e.RelatedLore ?? []).Should().NotContain("mm14.lore.adult-gold-draon");
        Get(LoreLinker.Link(mm14), "mm14.monster.adult-gold-draon").RelatedLore.Should()
            .Equal("mm14.lore.gold-dragon");

        // Declining a same-name lore removes the link; the mtf god lore is declined in the real data.
        var declined = mm14.Select(e => e.Id == "mm14.lore.doppelganger" ? e with { Disposition = EntityDisposition.Declined } : e).ToList();
        Get(LoreLinker.Link(declined), "mm14.monster.doppelganger").RelatedLore.Should().BeEmpty();
        Get(LoreLinker.Link(Load("mtf")), "mtf.god.corellon-larethian").RelatedLore.Should().BeEmpty();
    }

    [Fact]
    public void God_links_its_same_name_lore()
    {
        Get(LoreLinker.Link(Load("mtf")), "mtf.god.sehanine-moonbow").RelatedLore.Should().Equal("mtf.lore.sehanine-moonbow");
    }

    [Fact]
    public void Other_book_lore_never_linked()
    {
        var mm14 = Load("mm14");
        var mm24 = Load("mm24");
        var own = Get(LoreLinker.Link(mm24), "mm24.monster.doppelganger").RelatedLore!;
        own.Should().NotBeEmpty().And.OnlyContain(id => id.StartsWith("mm24."));
        Get(LoreLinker.Link(mm14), "mm14.monster.doppelganger").RelatedLore.Should().OnlyContain(id => id.StartsWith("mm14."));

        // Only mm14's Doppelganger lore is present: the mm24 monster of the same name gets nothing from it.
        var lonely = mm14.Where(e => e.Id == "mm14.lore.doppelganger").Concat(mm24.Where(e => e.Type == EntityType.Monster)).ToList();
        Get(LoreLinker.Link(lonely), "mm24.monster.doppelganger").RelatedLore.Should().BeEmpty();
    }

    [Fact]
    public void Lore_entities_get_null()
    {
        var linked = LoreLinker.Link(Load("mm14"));
        linked.Where(e => e.Type == EntityType.Lore).Should().OnlyContain(e => e.RelatedLore == null);
        linked.Where(e => e.Type != EntityType.Lore).Should().OnlyContain(e => e.RelatedLore != null);
    }

    [Fact]
    public void Unlinked_entity_gets_empty_list()
    {
        var feat = Get(LoreLinker.Link(Load("phb14")), "phb14.feat.alert");
        feat.RelatedLore.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Link_is_idempotent()
    {
        var once = LoreLinker.Link(Load("mm14"));
        var twice = LoreLinker.Link(once);
        twice.Select(e => string.Join('|', e.RelatedLore ?? [])).Should().Equal(once.Select(e => string.Join('|', e.RelatedLore ?? [])));
        Get(twice, "mm14.monster.beholder").Checks.Count(c => c.Name == LoreLinker.ByPageCheck).Should().Be(1);
    }

    [Fact]
    public void Apply_links_then_relatedLore_override_wins()
    {
        var o = new EntityOverrides([new FieldOverride("mm14.monster.doppelganger", "relatedLore", J("[]"), null, "no lore", At)], []);
        var r = OverrideMerger.Apply(Load("mm14"), o);
        Get(r.Entities, "mm14.monster.doppelganger").RelatedLore.Should().BeEmpty();
        // Without the override the linker's list is there.
        Get(OverrideMerger.Apply(Load("mm14"), EntityOverrides.Empty).Entities, "mm14.monster.doppelganger")
            .RelatedLore.Should().Equal("mm14.lore.doppelganger");
        // And an override survives a reapply.
        Get(OverrideMerger.Reapply(r.Entities, o).Entities, "mm14.monster.doppelganger").RelatedLore.Should().BeEmpty();
    }

    [Fact]
    public void Override_on_entity_without_computed_lore_applies_clean()
    {
        using var _ = new AssertionScope();
        foreach (var (id, jsonNullBaseline, emptyBaseline) in new (string, bool, string?)[]
        {
            ("phb14.feat.alert", false, null),          // computed []: absent baseline
            ("phb14.feat.alert", true, null),           // computed []: baseline recorded as JSON null
            ("phb14.feat.alert", false, "[]"),          // computed []: baseline recorded as []
            ("phb14.lore.dwarf", false, null),          // Lore entity: computed null
            ("phb14.lore.dwarf", true, null),
        })
        {
        var field = new FieldOverride(id, "relatedLore", J("[\"phb14.lore.dwarf\"]"),
            jsonNullBaseline ? J("null") : emptyBaseline is null ? null : J(emptyBaseline), "link", At,
            ExtractedAbsent: !jsonNullBaseline && emptyBaseline is null);
        var o = new EntityOverrides([field], []);

        foreach (var r in new[] { OverrideMerger.Apply(Load("phb14"), o), OverrideMerger.Reapply(OverrideMerger.Apply(Load("phb14"), o).Entities, o) })
        {
            var e = Get(r.Entities, id);
            e.RelatedLore.Should().Equal("phb14.lore.dwarf");
            e.Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck || c.Name == OverrideMerger.UnappliedCheck);
            e.Disposition.Should().Be(EntityDisposition.Accepted);
            r.Retired.Should().BeEmpty();
        }
        }
    }

    [Fact]
    public void Page_only_link_is_advisory_and_never_blocks_acceptance()
    {
        var plain = Get(OverrideMerger.Apply(Load("mm14"), EntityOverrides.Empty).Entities, "mm14.monster.beholder");
        plain.Checks.Should().Contain(c => c.Name == LoreLinker.ByPageCheck && !c.Passed);
        plain.Disposition.Should().Be(EntityDisposition.Accepted);
        plain.NeedsReview.Should().BeFalse();

        var other = new EntityEnvelope[] { plain with { Disposition = EntityDisposition.NeedsReview } };
        OverrideMerger.SetDisposition(other[0], null).Disposition.Should().Be(EntityDisposition.Accepted);

        var waive = new EntityOverrides([], [new Approval("mm14.monster.beholder", "fine", At, [LoreLinker.ByPageCheck])]);
        Get(OverrideMerger.Apply(Load("mm14"), waive).Entities, "mm14.monster.beholder").Disposition.Should().Be(EntityDisposition.Accepted);

        // An override that replaces the computed list drops the page-only flag with it.
        var replace = new EntityOverrides([new FieldOverride("mm14.monster.beholder", "relatedLore", J("[\"mm14.lore.beholders\"]"), null, "trim", At, true)], []);
        var kept = Get(OverrideMerger.Apply(Load("mm14"), replace).Entities, "mm14.monster.beholder");
        kept.RelatedLore.Should().Equal("mm14.lore.beholders");
        kept.Checks.Should().NotContain(c => c.Name == LoreLinker.ByPageCheck);
        kept.Disposition.Should().Be(EntityDisposition.Accepted);
    }
}