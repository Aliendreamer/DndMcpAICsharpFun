using System.Text.Json;
using System.Text.Json.Serialization;

using Akka.Actor;
using Akka.Serialization;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>The first event of a fight's journal: the fight as it was loaded from its rows, the base the later changes build on.</summary>
public sealed record FightStarted(FightState State);

/// <summary>
/// Writes the journal's events and snapshots as JSON. Bound only to the persisted types (<see cref="FightStarted"/>,
/// <see cref="FightChanged"/>, <see cref="FightState"/>), enums by name. The manifest carries a version; one this code
/// does not know throws, and the fight actor then falls back to the rows.
/// </summary>
public sealed class FightSerializer(ExtendedActorSystem system) : SerializerWithStringManifest(system)
{
    public const int SerializerId = 7101;
    public const string SerializerName = "dnd-fight";

    public const string StartedManifest = "fight.started.v1";
    public const string ChangedManifest = "fight.changed.v1";
    public const string StateManifest = "fight.state.v1";

    /// <summary>The types this serializer is bound to.</summary>
    public static IReadOnlyList<Type> BoundTypes { get; } = [typeof(FightStarted), typeof(FightChanged), typeof(FightState)];

    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new JsonStringEnumConverter() },
        // A renamed or removed field must not come back as an empty value: the data counts as unreadable instead, and
        // the fight starts again from its rows. A new field needs a default, or running fights fall back once.
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public override int Identifier => SerializerId;

    public override string Manifest(object o) => o switch
    {
        FightStarted => StartedManifest,
        FightChanged => ChangedManifest,
        FightState => StateManifest,
        _ => throw new ArgumentException($"{o.GetType().Name} is not a persisted fight type", nameof(o)),
    };

    public override byte[] ToBinary(object obj) => JsonSerializer.SerializeToUtf8Bytes(obj, obj.GetType(), Options);

    public override object FromBinary(byte[] bytes, string manifest) => manifest switch
    {
        StartedManifest => Read<FightStarted>(bytes),
        ChangedManifest => Read<FightChanged>(bytes),
        StateManifest => Read<FightState>(bytes),
        _ => throw new System.Runtime.Serialization.SerializationException($"Unknown fight manifest '{manifest}'"),
    };

    private static T Read<T>(byte[] bytes) where T : class =>
        JsonSerializer.Deserialize<T>(bytes, Options) ?? throw new System.Runtime.Serialization.SerializationException("The stored fight data is empty");
}