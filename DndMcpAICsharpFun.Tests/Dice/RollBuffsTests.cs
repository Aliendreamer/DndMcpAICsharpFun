using AwesomeAssertions;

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

    [Theory]
    [InlineData(RollBuff.Bless, RollPurposeKind.WeaponAttack, true)]
    [InlineData(RollBuff.Bless, RollPurposeKind.SpellAttack, true)]
    [InlineData(RollBuff.Bless, RollPurposeKind.Save, true)]
    [InlineData(RollBuff.Bane, RollPurposeKind.WeaponAttack, true)]
    [InlineData(RollBuff.Bane, RollPurposeKind.SpellAttack, true)]
    [InlineData(RollBuff.Bane, RollPurposeKind.Save, true)]
    [InlineData(RollBuff.Hex, RollPurposeKind.WeaponDamage, true)]
    [InlineData(RollBuff.HuntersMark, RollPurposeKind.WeaponDamage, true)]
    [InlineData(RollBuff.Bless, RollPurposeKind.WeaponDamage, false)]
    [InlineData(RollBuff.Hex, RollPurposeKind.Save, false)]
    [InlineData(RollBuff.HuntersMark, RollPurposeKind.WeaponAttack, false)]
    [InlineData(RollBuff.Bless, RollPurposeKind.Skill, false)]
    [InlineData(RollBuff.Bane, RollPurposeKind.Ability, false)]
    [InlineData(RollBuff.Bless, RollPurposeKind.Initiative, false)]
    [InlineData(RollBuff.Hex, RollPurposeKind.Free, false)]
    [InlineData(RollBuff.Bless, RollPurposeKind.Dm, false)]
    public void Applies_to_the_right_purposes(RollBuff buff, RollPurposeKind kind, bool applies) =>
        RollBuffs.AppliesTo(buff, kind).Should().Be(applies);

    [Fact]
    public void Dice_and_labels_are_fixed()
    {
        RollBuffs.Die(RollBuff.Bless).Should().Be((4, 1));
        RollBuffs.Die(RollBuff.Bane).Should().Be((4, -1));
        RollBuffs.Die(RollBuff.Hex).Should().Be((6, 1));
        RollBuffs.Die(RollBuff.HuntersMark).Should().Be((6, 1));
        RollBuffs.Label(RollBuff.HuntersMark).Should().Be("Hunter's Mark");
        RollBuffs.Text(RollBuff.Bless, 3).Should().Be("Bless 1d4: 3");
        RollBuffs.Text(RollBuff.Bane, 2).Should().Be("Bane 1d4: \u22122");
        RollBuffs.Text(RollBuff.Hex, 5).Should().Be("Hex 1d6: 5");
        RollBuffs.Text(RollBuff.HuntersMark, 6).Should().Be("Hunter's Mark 1d6: 6");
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
