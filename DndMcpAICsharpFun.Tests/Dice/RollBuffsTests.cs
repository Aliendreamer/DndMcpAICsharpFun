using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Tests.Dice;

public sealed class RollBuffsTests
{
    private sealed class Scripted(params int[] faces) : IRandomSource
    {
        private readonly Queue<int> _faces = new(faces);

        public int Next(int minInclusive, int maxExclusive) => _faces.TryDequeue(out var f) ? f : minInclusive;
    }

    private static DicePool Pool(RollMode mode = RollMode.Normal, int bonus = 0, params (int Size, int Count)[] dice)
    {
        var counts = dice.Length == 0 ? [(20, 1)] : dice;
        DicePool.TryCreate(counts.ToDictionary(d => d.Size, d => d.Count), mode, bonus, out var pool, out _).Should().BeTrue();
        return pool;
    }

    [Fact]
    public void Applies_to_the_right_purposes()
    {
        (RollBuff Buff, RollPurposeKind Kind, bool Applies)[] rows =
        [
            (RollBuff.Bless, RollPurposeKind.WeaponAttack, true), (RollBuff.Bless, RollPurposeKind.SpellAttack, true),
            (RollBuff.Bless, RollPurposeKind.Save, true), (RollBuff.Bane, RollPurposeKind.WeaponAttack, true),
            (RollBuff.Bane, RollPurposeKind.SpellAttack, true), (RollBuff.Bane, RollPurposeKind.Save, true),
            (RollBuff.Hex, RollPurposeKind.WeaponDamage, true), (RollBuff.HuntersMark, RollPurposeKind.WeaponDamage, true),
            (RollBuff.Bless, RollPurposeKind.WeaponDamage, false), (RollBuff.Hex, RollPurposeKind.Save, false),
            (RollBuff.HuntersMark, RollPurposeKind.WeaponAttack, false), (RollBuff.Bless, RollPurposeKind.Skill, false),
            (RollBuff.Bane, RollPurposeKind.Ability, false), (RollBuff.Bless, RollPurposeKind.Initiative, false),
            (RollBuff.Hex, RollPurposeKind.Free, false), (RollBuff.Bless, RollPurposeKind.Dm, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (buff, kind, applies) in rows)
            RollBuffs.AppliesTo(buff, kind).Should().Be(applies, $"{buff} on {kind}");
    }

    [Fact]
    public void Bless_adds_one_d4_to_the_total()
    {
        var result = new DiceRoller(new Scripted(12, 3)).Roll(Pool(bonus: 2), [RollBuff.Bless]);

        result.Total.Should().Be(12 + 2 + 3);
        result.Buffs.Should().ContainSingle().Which.Should().Be(new BuffRoll(RollBuff.Bless, 3));
    }

    [Fact]
    public void Bane_subtracts_its_d4()
    {
        new DiceRoller(new Scripted(12, 3)).Roll(Pool(), [RollBuff.Bane]).Total.Should().Be(9);
    }

    [Fact]
    public void Advantage_rolls_two_d20_and_one_d4()
    {
        var result = new DiceRoller(new Scripted(5, 17, 4)).Roll(Pool(RollMode.Advantage), [RollBuff.Bless]);

        result.Dice.Select(d => d.Face).Should().Equal(17, 5);
        result.Total.Should().Be(17 + 4);
        result.Buffs!.Single().Face.Should().Be(4);
    }

    [Fact]
    public void No_buffs_changes_nothing()
    {
        var result = new DiceRoller(new Scripted(12)).Roll(Pool());

        result.Total.Should().Be(12);
        result.Buffs.Should().BeNull();
    }
}
