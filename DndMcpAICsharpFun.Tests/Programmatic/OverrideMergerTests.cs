using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class OverrideMergerTests
{
    private static readonly DateTimeOffset At = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static JsonElement J(string json) => JsonDocument.Parse(json).RootElement.Clone();

    private static EntityEnvelope Grell(string cr = "\"2\"", IReadOnlyList<EntityCheck>? checks = null) => new(
        "mm14.monster.grell", EntityType.Monster, "Grell", "MM", "2014", 1,
        new FirstAppearance("MM", "2014", 1), [], [], "Grell text",
        J($$"""{"cr":{{cr}},"ac":[{"ac":12}]}"""),
        Checks: checks!);

    private static FieldOverride Ov(string field, string value, string? extracted = null) =>
        new("mm14.monster.grell", field, J(value), extracted is null ? null : J(extracted), "fix", At);

    [Fact]
    public void Reapply_onto_a_file_already_holding_the_override_is_idempotent_with_no_drift()
    {
        var o = new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], []);
        var once = OverrideMerger.Apply([Grell()], o).Entities[0];
        var again = OverrideMerger.Reapply([once], o).Entities[0];
        again.Fields.GetProperty("cr").GetString().Should().Be("3");
        again.Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
        again.Disposition.Should().Be(EntityDisposition.Accepted);
    }

    private static EntityEnvelope SubclassCompanions() => Grell() with { Id = "tce.subclass.beast-master-companions", Type = EntityType.Subclass };

    [Fact]
    public void Type_override_sets_the_entity_type()
    {
        var e = SubclassCompanions();
        var r = OverrideMerger.TrySet(e, "type", J("\"Rule\""), out var why);
        r.Should().NotBeNull(why);
        r!.Type.Should().Be(EntityType.Rule);
        r.Id.Should().Be(e.Id);
        r.CanonicalText.Should().Be(e.CanonicalText);
    }

    [Fact]
    public void Type_override_ignores_case()
    {
        OverrideMerger.TrySet(SubclassCompanions(), "type", J("\"rule\""), out _)!.Type.Should().Be(EntityType.Rule);
    }

    [Theory]
    [InlineData("\"Wizardry\"")]
    [InlineData("\"7\"")]
    [InlineData("7")]
    public void Type_override_refuses_unknown_type(string value)
    {
        OverrideMerger.TrySet(SubclassCompanions(), "type", J(value), out var why).Should().BeNull();
        why.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Type_override_reads_current_type()
    {
        OverrideMerger.GetValue(SubclassCompanions(), "type")!.Value.GetString().Should().Be("Subclass");
    }

    [Fact]
    public void Applying_a_type_override_file_changes_the_type_and_reapply_is_stable()
    {
        var ov = new FieldOverride("tce.subclass.beast-master-companions", "type", J("\"Rule\""), J("\"Subclass\""), "not a subclass", At);
        var o = new EntityOverrides([ov], []);
        var once = OverrideMerger.Apply([SubclassCompanions()], o).Entities.Single();
        once.Type.Should().Be(EntityType.Rule);
        once.Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
        var again = OverrideMerger.Reapply([once], o).Entities.Single();
        again.Type.Should().Be(EntityType.Rule);
        again.Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
    }

    private const string StatLines = "Armor Class 12 natural armor hit points sixty";
    private const string LoreLines = "Grells hunt in the dark caverns beneath the mountains of the north.\nThey paralyze prey with tentacles before devouring every last morsel.";
    private const string RescueIdValue = "mm14.lore.grell-trimmed";

    private static EntityEnvelope TextGrell() => Grell() with { CanonicalText = StatLines + "\n" + LoreLines };

    private static FieldOverride TextOv(string id = "mm14.monster.grell") =>
        new(id, "canonicalText", J(JsonSerializer.Serialize(StatLines)), J(JsonSerializer.Serialize(StatLines + "\n" + LoreLines)), "trim", At);

    [Fact]
    public void Apply_creates_rescue_for_text_an_override_removed()
    {
        var r = OverrideMerger.Apply([TextGrell()], new EntityOverrides([TextOv()], []));
        var rescue = r.Entities.Should().ContainSingle(e => e.Id == RescueIdValue).Subject;
        rescue.Type.Should().Be(EntityType.Lore);
        rescue.Disposition.Should().Be(EntityDisposition.NeedsReview);
        rescue.NeedsReview.Should().BeTrue();
        rescue.CanonicalText.Should().Contain("paralyze prey");
    }

    [Fact]
    public void Reapply_twice_keeps_exactly_one_rescue()
    {
        var o = new EntityOverrides([TextOv()], []);
        var first = OverrideMerger.Apply([TextGrell()], o);
        var second = OverrideMerger.Reapply(first.Entities, o);
        var third = OverrideMerger.Reapply(second.Entities, o);
        third.Entities.Count(e => TrimRescue.IsRescueId(e.Id)).Should().Be(1);
        third.Entities.Single(e => TrimRescue.IsRescueId(e.Id)).Id.Should().Be(RescueIdValue);
        third.Entities.Single(e => TrimRescue.IsRescueId(e.Id)).CanonicalText
            .Should().Be(first.Entities.Single(e => TrimRescue.IsRescueId(e.Id)).CanonicalText);
    }

    [Fact]
    public void Decline_of_rescue_persists()
    {
        var o = new EntityOverrides([TextOv()], [], [new Decline(RescueIdValue, "junk", At)]);
        var r = OverrideMerger.Apply([TextGrell()], o);
        r.Entities.Single(e => e.Id == RescueIdValue).Disposition.Should().Be(EntityDisposition.Declined);
        r.OrphanedEntityIds.Should().NotContain(RescueIdValue);
    }

    [Fact]
    public void Rescue_disappears_when_text_is_held_again()
    {
        var other = Grell() with { Id = "mm14.lore.other", Type = EntityType.Lore, Name = "Other", CanonicalText = "Other\n" + LoreLines };
        var r = OverrideMerger.Apply([TextGrell(), other], new EntityOverrides([TextOv()], []));
        r.Entities.Should().NotContain(e => TrimRescue.IsRescueId(e.Id));
    }

    [Fact]
    public void Override_on_rescue_applies()
    {
        var edit = new FieldOverride(RescueIdValue, "canonicalText", J("\"Edited rescue text\""), null, "edit", At);
        var r = OverrideMerger.Apply([TextGrell()], new EntityOverrides([TextOv(), edit], []));
        r.Entities.Single(e => e.Id == RescueIdValue).CanonicalText.Should().Be("Edited rescue text");
        r.OrphanedEntityIds.Should().NotContain(RescueIdValue);
    }

    [Fact]
    public void Apply_keeps_an_extracted_entity_whose_id_ends_in_trimmed()
    {
        var m = Grell() with { Id = "x.monster.foo-trimmed" };
        OverrideMerger.Apply([m], new EntityOverrides([], [])).Entities.Should().ContainSingle(e => e.Id == "x.monster.foo-trimmed");
    }

    [Fact]
    public void Rescue_check_reason_names_the_host()
    {
        var r = OverrideMerger.Apply([TextGrell()], new EntityOverrides([TextOv()], []));
        r.Entities.Single(e => e.Id == RescueIdValue).Checks.Should().Contain(c => c.Reason.Contains("mm14.monster.grell"));
    }

    [Fact]
    public void Reapply_after_drift_yields_the_same_rescue_text()
    {
        var drifted = TextGrell() with { CanonicalText = StatLines + "\n" + LoreLines + "\nAnd some further extractor line that is long enough." };
        var o = new EntityOverrides([TextOv()], []);
        var first = OverrideMerger.Apply([drifted], o);
        first.Entities.Single(e => e.Id == "mm14.monster.grell").Checks.Should().Contain(c => c.Name == OverrideMerger.DriftCheck);
        var again = OverrideMerger.Reapply(first.Entities, o);
        again.Entities.Single(e => e.Id == RescueIdValue).CanonicalText
            .Should().Be(first.Entities.Single(e => e.Id == RescueIdValue).CanonicalText);
    }

    [Fact]
    public void Retired_override_still_rescues_text_only_the_old_extraction_had()
    {
        var retiredHost = Grell() with { CanonicalText = StatLines };
        var r = OverrideMerger.Apply([retiredHost], new EntityOverrides([TextOv()], []));
        r.Retired.Should().ContainSingle();
        r.Entities.Single(e => e.Id == RescueIdValue).CanonicalText.Should().Contain("paralyze prey");
    }

    [Fact]
    public void Reapply_drops_a_stale_rescue_once_its_text_is_held()
    {
        var o = new EntityOverrides([TextOv()], []);
        var first = OverrideMerger.Apply([TextGrell()], o);
        var other = Grell() with { Id = "mm14.lore.other", Type = EntityType.Lore, Name = "Other", CanonicalText = "Other\n" + LoreLines };
        var again = OverrideMerger.Reapply([.. first.Entities, other], o);
        again.Entities.Should().NotContain(e => TrimRescue.IsRescueId(e.Id));
    }

    [Fact]
    public void Approval_of_a_rescue_survives_reapply()
    {
        var o = new EntityOverrides([TextOv()], [new Approval(RescueIdValue, "ok", At, ["text-complete"])]);
        var first = OverrideMerger.Apply([TextGrell()], o);
        first.Entities.Single(e => e.Id == RescueIdValue).Disposition.Should().Be(EntityDisposition.Accepted);
        var again = OverrideMerger.Reapply(first.Entities, o);
        again.Entities.Single(e => e.Id == RescueIdValue).Disposition.Should().Be(EntityDisposition.Accepted);
    }

    [Fact]
    public void Override_on_a_rescue_survives_reapply_without_drift()
    {
        var edit = new FieldOverride(RescueIdValue, "canonicalText", J("\"Edited rescue text\""), null, "edit", At);
        var o = new EntityOverrides([TextOv(), edit], []);
        var first = OverrideMerger.Apply([TextGrell()], o);
        var again = OverrideMerger.Reapply(first.Entities, o);
        var rescue = again.Entities.Single(e => e.Id == RescueIdValue);
        rescue.CanonicalText.Should().Be("Edited rescue text");
        rescue.Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("42")]
    public void Reapply_without_a_string_baseline_creates_no_rescue(string? extracted)
    {
        var ov = new FieldOverride("mm14.monster.grell", "canonicalText", J(JsonSerializer.Serialize(StatLines)),
            extracted is null ? null : J(extracted), "trim", At);
        var host = Grell() with { CanonicalText = StatLines };
        var r = OverrideMerger.Reapply([host], new EntityOverrides([ov], []));
        r.Entities.Should().NotContain(e => TrimRescue.IsRescueId(e.Id));
    }

    [Fact]
    public void Declined_host_gets_no_rescue()
    {
        var o = new EntityOverrides([TextOv()], [], [new Decline("mm14.monster.grell", "junk", At)]);
        var r = OverrideMerger.Apply([TextGrell()], o);
        r.Entities.Should().NotContain(e => TrimRescue.IsRescueId(e.Id));
    }

    [Fact]
    public void Reapply_sets_a_new_override_and_waives_failed_checks_with_an_approval()
    {
        var failing = Grell(checks: [new EntityCheck("stat-block-tail", false, "tail")]);
        var o = new EntityOverrides(
            [Ov("fields.cr", "\"3\"", "\"2\"")],
            [new Approval("mm14.monster.grell", "verified", At, ["stat-block-tail"])]);
        var e = OverrideMerger.Reapply([failing], o).Entities[0];
        e.Fields.GetProperty("cr").GetString().Should().Be("3");
        e.Disposition.Should().Be(EntityDisposition.Accepted);
        e.NeedsReview.Should().BeFalse();
    }

    [Fact]
    public void Reapply_drops_a_stale_drift_check_once_the_value_matches()
    {
        var o = new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], []);
        var stale = Grell("\"3\"", [new EntityCheck(OverrideMerger.DriftCheck, false, "extraction changed under your override at fields.cr: was \"2\", now \"4\"")]);
        var e = OverrideMerger.Reapply([stale], o).Entities[0];
        e.Checks.Should().BeEmpty();
        e.Disposition.Should().Be(EntityDisposition.Accepted);
    }

    [Fact]
    public void Override_applied()
    {
        var o = new EntityOverrides([Ov("fields.cr", "\"3\"")], []);
        var r = OverrideMerger.Apply([Grell()], o);
        r.Entities[0].Fields.GetProperty("cr").GetString().Should().Be("3");
    }

    [Fact]
    public void Override_applied_to_array_index_and_roots()
    {
        var o = new EntityOverrides([Ov("fields.ac.0.ac", "15"), Ov("name", "\"Grell X\"")], []);
        var e = OverrideMerger.Apply([Grell()], o).Entities[0];
        e.Fields.GetProperty("ac")[0].GetProperty("ac").GetInt32().Should().Be(15);
        e.Name.Should().Be("Grell X");
    }

    [Fact]
    public void Override_survives_rerun()
    {
        var o = new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], []);
        var first = OverrideMerger.Apply([Grell()], o).Entities[0];
        var second = OverrideMerger.Apply([Grell()], o).Entities[0];
        second.Fields.GetProperty("cr").GetString().Should().Be("3");
        second.Checks.Should().BeEquivalentTo(first.Checks);
        second.Disposition.Should().Be(EntityDisposition.Accepted);
    }

    [Fact]
    public void Drift_flags_entity()
    {
        var o = new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], [new Approval("mm14.monster.grell", "ok", At)]);
        var e = OverrideMerger.Apply([Grell("\"4\"")], o).Entities[0];
        e.Fields.GetProperty("cr").GetString().Should().Be("3");
        e.Checks.Should().ContainSingle(c => c.Name == "override-drift" && !c.Passed
            && c.Reason.Contains("was \"2\"") && c.Reason.Contains("now \"4\""));
        e.Disposition.Should().Be(EntityDisposition.NeedsReview);
        e.NeedsReview.Should().BeTrue();
    }

    [Fact]
    public void Orphan_reported_and_kept()
    {
        var o = new EntityOverrides(
            [new FieldOverride("mm14.monster.gone", "fields.cr", J("\"1\""), null, "x", At)],
            [new Approval("mm14.monster.gone2", "x", At)]);
        var r = OverrideMerger.Apply([Grell()], o);
        r.OrphanedEntityIds.Should().BeEquivalentTo(["mm14.monster.gone", "mm14.monster.gone2"]);
        r.Entities.Should().ContainSingle().Which.Fields.GetProperty("cr").GetString().Should().Be("2");
        o.Overrides.Should().HaveCount(1);
    }

    [Fact]
    public void Approval_accepts_failed_entity()
    {
        var e = Grell(checks: [new EntityCheck("hp-math", false, "bad")]);
        var approval = new Approval(e.Id, "ok", At, ["hp-math"]);
        OverrideMerger.SetDisposition(e, null).Disposition.Should().Be(EntityDisposition.NeedsReview);
        var accepted = OverrideMerger.SetDisposition(e, approval);
        accepted.Disposition.Should().Be(EntityDisposition.Accepted);
        accepted.NeedsReview.Should().BeFalse();

        var viaApply = OverrideMerger.Apply([e], new EntityOverrides([], [approval]));
        viaApply.Entities[0].Disposition.Should().Be(EntityDisposition.Accepted);
    }

    [Fact]
    public void Approval_is_sticky_to_the_checks_it_waived()
    {
        // R24: the admin waived hp-matches-dice; a later run that ALSO fails ability-modifiers is back in review.
        var approval = new Approval("mm14.monster.grell", "checked the page", At, ["hp-matches-dice"]);
        var o = new EntityOverrides([], [approval]);

        var sameFailure = Grell(checks: [new EntityCheck("hp-matches-dice", false, "hp 45 vs 10d8")]);
        OverrideMerger.Apply([sameFailure], o).Entities[0].Disposition.Should().Be(EntityDisposition.Accepted);

        var newFailure = Grell(checks:
        [
            new EntityCheck("hp-matches-dice", false, "hp 45 vs 10d8"),
            new EntityCheck("ability-modifiers", false, "STR 18 (+2)"),
        ]);
        var r = OverrideMerger.Apply([newFailure], o).Entities[0];
        r.Disposition.Should().Be(EntityDisposition.NeedsReview);
        r.NeedsReview.Should().BeTrue();

        var onlyNew = Grell(checks: [new EntityCheck("ability-modifiers", false, "STR 18 (+2)")]);
        OverrideMerger.Apply([onlyNew], o).Entities[0].Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    [Fact]
    public void Legacy_approval_without_waived_checks_waives_nothing()
    {
        var e = Grell(checks: [new EntityCheck("hp-math", false, "bad")]);
        OverrideMerger.Apply([e], new EntityOverrides([], [new Approval(e.Id, "ok", At)]))
            .Entities[0].Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    [Fact]
    public void Drift_and_unapplied_are_never_waivable_even_if_listed()
    {
        var e = Grell(checks: [new EntityCheck(OverrideMerger.DriftCheck, false, "x")]);
        var approval = new Approval(e.Id, "ok", At, [OverrideMerger.DriftCheck, OverrideMerger.UnappliedCheck]);
        OverrideMerger.SetDisposition(e, approval).Disposition.Should().Be(EntityDisposition.NeedsReview);
        OverrideMerger.WaivableFailedChecks(e).Should().BeEmpty();
    }

    [Fact]
    public void Programmatic_entity_disposition_is_always_derived()
    {
        // A programmatic entity carrying a stale NeedsReview with no checks/overrides is still re-derived.
        var e = Grell(checks: []) with
        {
            DataSource = DataSources.Programmatic,
            Disposition = EntityDisposition.NeedsReview,
            NeedsReview = true,
        };
        OverrideMerger.Apply([e], EntityOverrides.Empty).Entities[0].Disposition.Should().Be(EntityDisposition.Accepted);
    }

    [Fact]
    public void Clean_entity_accepted()
    {
        var e = Grell(checks: [new EntityCheck("hp-math", true, "")]) with { NeedsReview = true };
        var r = OverrideMerger.SetDisposition(e, null);
        r.Disposition.Should().Be(EntityDisposition.Accepted);
        r.NeedsReview.Should().BeFalse();
    }

    [Fact]
    public void Invalid_path_rejected()
    {
        var e = Grell();
        OverrideMerger.ValidatePath(e, "fields.nope.x").Should().BeFalse();
        OverrideMerger.ValidatePath(e, "bogus").Should().BeFalse();
        OverrideMerger.ValidatePath(e, "fields.cr").Should().BeTrue();
        OverrideMerger.ValidatePath(e, "fields.ac.0.ac").Should().BeTrue();
        OverrideMerger.ValidatePath(e, "fields.ac.5.ac").Should().BeFalse();
        OverrideMerger.ValidatePath(e, "name").Should().BeTrue();
        OverrideMerger.ValidatePath(e, "canonicalText").Should().BeTrue();
    }

    [Theory]
    [InlineData("fields.")]
    [InlineData("fields..cr")]
    [InlineData("fields.cr.")]
    [InlineData("fields.ac..ac")]
    public void Empty_path_segments_rejected(string path)
    {
        OverrideMerger.ValidatePath(Grell(), path).Should().BeFalse();
    }

    [Fact]
    public void Empty_path_segment_in_stored_override_is_unapplied_not_written()
    {
        var o = new EntityOverrides([Ov("fields.", "1")], []);
        var e = OverrideMerger.Apply([Grell()], o).Entities[0];
        e.Fields.EnumerateObject().Select(p => p.Name).Should().BeEquivalentTo("cr", "ac");
        e.Checks.Should().Contain(c => c.Name == OverrideMerger.UnappliedCheck && !c.Passed);
    }

    private static EntityEnvelope WithFields(string json, IReadOnlyList<EntityCheck>? checks = null) =>
        Grell(checks: checks) with { Fields = J(json) };

    [Fact]
    public void Unapplied_override_sends_entity_to_review()
    {
        // "ac" parent removed by re-extraction
        var e = WithFields("""{"cr":"2"}""");
        var o = new EntityOverrides([Ov("fields.ac.0.ac", "15")], []);
        var r = OverrideMerger.Apply([e], o).Entities[0];
        r.Checks.Should().ContainSingle(c => c.Name == "override-unapplied" && !c.Passed
            && c.Reason.Contains("fields.ac.0.ac"));
        r.Disposition.Should().Be(EntityDisposition.NeedsReview);
        r.NeedsReview.Should().BeTrue();

        var approved = OverrideMerger.Apply([e], new EntityOverrides(o.Overrides, [new Approval(e.Id, "ok", At)]));
        approved.Entities[0].Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    [Fact]
    public void Wrong_value_kind_is_unapplied()
    {
        var o = new EntityOverrides([Ov("name", "5")], []);
        var r = OverrideMerger.Apply([Grell()], o).Entities[0];
        r.Name.Should().Be("Grell");
        r.Checks.Should().ContainSingle(c => c.Name == "override-unapplied");
        r.Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    [Fact]
    public void Override_relatedLore_replaces_list()
    {
        var e = Grell() with { RelatedLore = ["a"] };
        var o = new EntityOverrides([Ov("relatedLore", """["b","c"]""")], []);
        var r = OverrideMerger.Apply([e], o).Entities[0];
        r.RelatedLore.Should().Equal("b", "c");
        r.Checks.Should().NotContain(c => c.Name == OverrideMerger.UnappliedCheck);
    }

    [Fact]
    public void Override_relatedLore_rejects_non_array()
    {
        var o = new EntityOverrides([Ov("relatedLore", "\"b\"")], []);
        var lore = Grell() with { Id = "mm14.lore.grell", Type = EntityType.Lore, Name = "Grell" };
        var r = OverrideMerger.Apply([Grell(), lore], o).Entities[0];
        r.RelatedLore.Should().Equal("mm14.lore.grell"); // the rejected override leaves the linker's non-empty computed list
        r.Checks.Should().ContainSingle(c => c.Name == OverrideMerger.UnappliedCheck
            && c.Reason.Contains("value must be an array of strings"));
    }

    [Fact]
    public void Envelope_without_relatedLore_roundtrips_null()
    {
        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var json = JsonSerializer.Serialize(Grell(), web);
        json.Should().NotContain("relatedLore");
        var back = JsonSerializer.Deserialize<EntityEnvelope>(json, web)!;
        back.RelatedLore.Should().BeNull();
        JsonSerializer.Serialize(back, web).Should().NotContain("relatedLore");
    }

    [Fact]
    public void Object_key_order_does_not_drift()
    {
        var e = WithFields("""{"speed":{"walk":30,"fly":60},"list":[1,2]}""");
        var o = new EntityOverrides([Ov("fields.speed", """{"walk":30,"fly":90}""", """{"fly":60,"walk":30}""")], []);
        var r = OverrideMerger.Apply([e], o).Entities[0];
        r.Checks.Should().BeEmpty();
        r.Fields.GetProperty("speed").GetProperty("fly").GetInt32().Should().Be(90);
    }

    [Fact]
    public void Array_order_and_changed_object_value_drift()
    {
        var e = WithFields("""{"speed":{"walk":30,"fly":60},"list":[2,1]}""");
        var o = new EntityOverrides(
            [Ov("fields.list", "[3]", "[1,2]"), Ov("fields.speed", "{}", """{"walk":30,"fly":40}""")], []);
        var r = OverrideMerger.Apply([e], o).Entities[0];
        r.Checks.Count(c => c.Name == "override-drift").Should().Be(2);
        r.Checks.Should().Contain(c => c.Reason.Contains("at fields.list:"));
    }

    [Fact]
    public void Numeric_forms_compare_by_value()
    {
        // JsonNode.DeepEquals compares numbers by value: 2 and 2.0 are equal (no drift).
        var e = WithFields("""{"cr":2.0}""");
        var o = new EntityOverrides([Ov("fields.cr", "3", "2")], []);
        OverrideMerger.Apply([e], o).Entities[0].Checks.Should().BeEmpty();
        var e2 = WithFields("""{"cr":2.5}""");
        OverrideMerger.Apply([e2], o).Entities[0].Checks.Should().ContainSingle(c => c.Name == "override-drift");
    }

    [Fact]
    public void Drift_reason_names_field()
    {
        var o = new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], []);
        var r = OverrideMerger.Apply([Grell("\"4\"")], o).Entities[0];
        r.Checks.Single().Reason.Should().StartWith("extraction changed under your override at fields.cr: was");
    }

    [Fact]
    public void ValidatePath_allows_new_leaf_and_null_value()
    {
        var e = WithFields("""{"speed":{"walk":30},"legendary":null}""");
        OverrideMerger.ValidatePath(e, "fields.speed.fly").Should().BeTrue();
        OverrideMerger.ValidatePath(e, "fields.legendary").Should().BeTrue();
        OverrideMerger.ValidatePath(e, "fields.nope.x").Should().BeFalse();
        OverrideMerger.ValidatePath(e, "fields.speed.walk.x").Should().BeFalse();
    }

    [Fact]
    public void Two_overrides_same_field_last_wins_drift_vs_original()
    {
        var o = new EntityOverrides(
            [Ov("fields.cr", "\"3\"", "\"2\""), Ov("fields.cr", "\"5\"", "\"2\"")], []);
        var r = OverrideMerger.Apply([Grell("\"2\"")], o).Entities[0];
        r.Fields.GetProperty("cr").GetString().Should().Be("5");
        r.Checks.Should().BeEmpty();
        r.Disposition.Should().Be(EntityDisposition.Accepted);
    }

    [Theory]
    [InlineData(new[] { "entry-level" }, EntityDisposition.Accepted)]
    [InlineData(new[] { "entry-level", "name-words-known" }, EntityDisposition.Accepted)]
    [InlineData(new[] { "name-words-known" }, EntityDisposition.NeedsReview)]
    [InlineData(new[] { "entry-level", "text-complete" }, EntityDisposition.NeedsReview)]
    [InlineData(new[] { "entry-level", OverrideMerger.DriftCheck }, EntityDisposition.NeedsReview)]
    public void Entry_level_is_advisory_alone_or_with_name_words_known(string[] failed, EntityDisposition expected)
    {
        var e = Grell(checks: failed.Select(n => new EntityCheck(n, false, "why")).ToList());
        var r = OverrideMerger.SetDisposition(e, null);
        r.Disposition.Should().Be(expected);
        r.NeedsReview.Should().Be(expected == EntityDisposition.NeedsReview);
        r.Checks.Should().HaveCount(failed.Length);
    }

    private static FieldOverride OvText(string value, string extracted) =>
        new("mm14.monster.grell", "canonicalText", J(JsonSerializer.Serialize(value)), J(JsonSerializer.Serialize(extracted)), "fix", At);

    [Fact]
    public void Apply_retires_an_override_the_extraction_now_matches()
    {
        var ov = Ov("fields.cr", "\"3\"", "\"2\"");
        var r = OverrideMerger.Apply([Grell("\"3\"")], new EntityOverrides([ov], []));
        r.Retired.Should().ContainSingle().Which.Should().Be(ov);
        r.Entities[0].Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
        r.Entities[0].Fields.GetProperty("cr").GetString().Should().Be("3");
    }

    [Fact]
    public void Apply_keeps_an_override_quietly_when_extraction_got_closer()
    {
        var o = new EntityOverrides([OvText("Grell text", "Grell text SIDEBAR junk")], []);
        var r = OverrideMerger.Apply([Grell() with { CanonicalText = "Grell text junk" }], o);
        r.Retired.Should().BeEmpty();
        r.Entities[0].CanonicalText.Should().Be("Grell text");
        r.Entities[0].Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Fact]
    public void Apply_flags_drift_when_extraction_got_worse()
    {
        var o = new EntityOverrides([OvText("Grell text", "Grell text SIDEBAR junk")], []);
        var r = OverrideMerger.Apply([Grell() with { CanonicalText = "totally different" }], o);
        r.Retired.Should().BeEmpty();
        r.Entities[0].CanonicalText.Should().Be("Grell text");
        r.Entities[0].Checks.Should().Contain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Fact]
    public void Apply_unchanged_extraction_applies_without_drift()
    {
        var r = OverrideMerger.Apply([Grell()], new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], []));
        r.Retired.Should().BeEmpty();
        r.Entities[0].Fields.GetProperty("cr").GetString().Should().Be("3");
        r.Entities[0].Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Fact]
    public void Apply_cosmetic_reextraction_difference_applies_without_drift()
    {
        var o = new EntityOverrides([OvText("Grell fixed text", "Grell foo-\nbar  text")], []);
        var r = OverrideMerger.Apply([Grell() with { CanonicalText = "Grell foobar text" }], o);
        r.Retired.Should().BeEmpty();
        r.Entities[0].CanonicalText.Should().Be("Grell fixed text");
        r.Entities[0].Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Fact]
    public void Apply_absent_field_is_never_retired()
    {
        var e = Grell() with { Fields = J("""{"ac":[{"ac":12}]}""") };
        var r = OverrideMerger.Apply([e], new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], []));
        r.Retired.Should().BeEmpty();
        r.Entities[0].Checks.Should().Contain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Fact]
    public void Apply_retires_one_override_and_drifts_another()
    {
        var o = new EntityOverrides(
            [Ov("fields.cr", "\"3\"", "\"2\""), Ov("fields.ac.0.ac", "15", "10")], []);
        var r = OverrideMerger.Apply([Grell("\"3\"")], o);
        r.Retired.Should().ContainSingle().Which.Field.Should().Be("fields.cr");
        r.Entities[0].Fields.GetProperty("ac")[0].GetProperty("ac").GetInt32().Should().Be(15);
        r.Entities[0].Checks.Should().ContainSingle(c => c.Name == OverrideMerger.DriftCheck)
            .Which.Reason.Should().Contain("fields.ac.0.ac");
    }

    [Fact]
    public void Apply_retires_a_null_override_when_the_extraction_lacks_the_field()
    {
        var e = Grell() with { Fields = J("""{"ac":[{"ac":12}]}""") };
        var r = OverrideMerger.Apply([e], new EntityOverrides([Ov("fields.cr", "null", "\"2\"")], []));
        r.Retired.Should().ContainSingle().Which.Field.Should().Be("fields.cr");
        r.Entities[0].Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Fact]
    public void Apply_retires_a_null_override_when_the_extracted_field_is_null()
    {
        var r = OverrideMerger.Apply([Grell("null")], new EntityOverrides([Ov("fields.cr", "null", "\"2\"")], []));
        r.Retired.Should().ContainSingle().Which.Field.Should().Be("fields.cr");
        r.Entities[0].Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
    }

    [Fact]
    public void Notes_are_no_reviewed_field_overrides_keep_them_and_raise_no_drift()
    {
        var withNotes = Grell() with { Notes = [new EntityNote("Bigby", "A margin aside.", 1)] };
        var r = OverrideMerger.Apply([withNotes], new EntityOverrides([Ov("fields.cr", "\"3\"", "\"2\"")], []));
        r.Entities[0].Notes.Should().ContainSingle().Which.Text.Should().Be("A margin aside.");
        r.Entities[0].Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
        r.Entities[0].Fields.GetProperty("cr").GetString().Should().Be("3");
    }

    [Fact]
    public void Apply_keeps_a_null_override_when_the_extraction_still_holds_a_value()
    {
        var r = OverrideMerger.Apply([Grell("\"2\"")], new EntityOverrides([Ov("fields.cr", "null", "\"2\"")], []));
        r.Retired.Should().BeEmpty();
    }

    private static readonly Decline GrellDecline = new("mm14.monster.grell", "junk", At);

    [Fact]
    public void Declined_entity_with_failing_checks_is_declined_not_needs_review()
    {
        var failing = Grell(checks: [new EntityCheck("stat-block-tail", false, "tail")]);
        var e = OverrideMerger.Apply([failing], new EntityOverrides([], [], [GrellDecline])).Entities[0];
        e.Disposition.Should().Be(EntityDisposition.Declined);
        e.NeedsReview.Should().BeFalse();
    }

    [Fact]
    public void Declined_entity_with_an_approval_is_still_declined()
    {
        var failing = Grell(checks: [new EntityCheck("stat-block-tail", false, "tail")]);
        var o = new EntityOverrides([], [new Approval("mm14.monster.grell", "ok", At, ["stat-block-tail"])], [GrellDecline]);
        OverrideMerger.Apply([failing], o).Entities[0].Disposition.Should().Be(EntityDisposition.Declined);
        OverrideMerger.Reapply([failing], o).Entities[0].Disposition.Should().Be(EntityDisposition.Declined);
    }

    [Fact]
    public void Not_declined_entity_is_unchanged_and_orphan_declines_are_listed()
    {
        var o = new EntityOverrides([], [], [new Decline("mm14.lore.gone", "junk", At)]);
        var r = OverrideMerger.Apply([Grell()], o);
        r.Entities[0].Disposition.Should().Be(EntityDisposition.Accepted);
        r.OrphanedEntityIds.Should().Equal("mm14.lore.gone");
    }
}