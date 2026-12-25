using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Tools.GapAudit;

using Xunit;

namespace DndMcpAICsharpFun.Tests.GapAudit;

public sealed class FieldComparerTests
{
    // ours, theirs, the file list, removed fields -> the states of the rows
    private static readonly (string Rule, string Field, string Ours, string Theirs, string FileList, bool Removed, FieldState? Expected)[] Rows =
    [
        ("we lack it", "level", "{}", "3", "{}", false, FieldState.Added),
        ("an empty value of ours is not held", "cr", """{"cr":{}}""", "\"1\"", "{}", false, FieldState.Added),
        ("an empty value of theirs says nothing", "level", """{"level":3}""", "\"\"", "{}", false, null),
        ("a review removed it", "level", """{"level":null}""", "3", "{}", true, FieldState.RemovedByReview),
        ("the file list has the same weight", "weight", "{}", "10.0", """{"weight":10}""", false, FieldState.Agree),
        ("the file list has another weight", "weight", "{}", "12", """{"weight":10}""", false, FieldState.Disagree),
        ("the file list has the package", "startingEquipment", "{}", "[\"x\"]", """{"startingEquipment":{}}""", false, FieldState.HeldElsewhere),
        ("a number written as text", "charges", """{"charges":7}""", "\"7\"", "{}", false, FieldState.Agree),
        ("another number", "level", """{"level":3}""", "4", "{}", false, FieldState.Disagree),
        ("case", "rarity", """{"rarity":"Very Rare"}""", "\"very rare\"", "{}", false, FieldState.Agree),
        ("order of a text list", "size", """{"size":["S","M"]}""", "[\"M\",\"S\"]", "{}", false, FieldState.Agree),
        ("spaces in a dice formula", "hp", """{"hp":{"average":9,"formula":"2d8 + 2"}}""", """{"average":9,"formula":"2d8+2"}""", "{}", false, FieldState.Agree),
        ("a rule in words is no other number", "hp", """{"hp":{"special":"5 plus five times your level"}}""", """{"average":50}""", "{}", false, null),
        ("another average", "hp", """{"hp":{"average":9,"formula":"2d8"}}""", """{"average":11,"formula":"2d8"}""", "{}", false, FieldState.Disagree),
        ("an armour class with its origin", "ac", """{"ac":[{"ac":17,"from":["natural armor"]}]}""", "[17]", "{}", false, FieldState.Agree),
        ("a rating with its lair rating", "cr", """{"cr":{"cr":"5","lair":"6"}}""", "\"5\"", "{}", false, FieldState.Agree),
        ("attunement is only held or not", "reqAttune", """{"reqAttune":"by a wizard"}""", "true", "{}", false, FieldState.Agree),
        ("a flag that is not set is no gap", "ritual", "{}", "false", "{}", false, null),
        ("a flag we set and they do not", "ritual", """{"ritual":true}""", "false", "{}", false, FieldState.Disagree),
    ];

    [Fact]
    public void Each_value_is_classified_by_what_we_hold()
    {
        using var scope = new AssertionScope();
        foreach (var row in Rows)
        {
            var ours = GapData.Ours(
                "phb14", EntityType.Item, "Thing", fields: row.Ours,
                removed: row.Removed ? [row.Field] : [], fileList: row.FileList);
            var theirs = GapData.Theirs(EntityType.Item, "Thing", fields: $$"""{"{{row.Field}}":{{row.Theirs}}}""");

            var states = FieldComparer.Compare(ours, theirs);

            states.Should().Equal(
                row.Expected is { } state ? [(row.Field, state)] : Array.Empty<(string, FieldState)>(), row.Rule);
        }
    }
}