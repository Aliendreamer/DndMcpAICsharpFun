using System.Reflection;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Maps;

using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Di;

/// <summary>
/// Every writer takes the announcer as an optional last parameter, so a wiring mistake would not fail the build: the writer
/// would silently announce to nobody. This builds the app's own service collection and checks that each one holds the real one.
/// </summary>
public sealed class LiveAnnouncerWiringTests
{
    private static readonly Type[] Writers =
    [
        typeof(CampaignRepository),
        typeof(CampaignMemberService),
        typeof(HeroRepository),
        typeof(HeroAuraRepository),
        typeof(HeroSpellLoadoutRepository),
        typeof(HistoryRepository),
        typeof(NoteRepository),
        typeof(EncounterLibraryRepository),
        typeof(CampaignLogRepository),
        typeof(CombatRepository),
        typeof(BastionRepository),
        typeof(UserAdminService),
        typeof(UserPurgeService),
        typeof(MapRepository),
        typeof(MapLibraryRepository),
        typeof(DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository),
        typeof(DndMcpAICsharpFun.Features.Campaigns.HeroPlaceRepository),
    ];

    private static ServiceProvider Build()
    {
        var services = FullContainerScopeValidationTests.BuildServiceCollection(
            FullContainerScopeValidationTests.BuildMinimalConfig());
        services.AddLiveUpdates();
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    private static T? HeldOf<T>(object owner)
    {
        var fields = owner.GetType()
            .GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            .Where(f => f.FieldType == typeof(T))
            .ToList();
        return fields.Count == 1 ? (T?)fields[0].GetValue(owner) : default;
    }

    [Fact]
    public void TheApp_WiresEveryWriterToTheRealAnnouncerAndTheAdminToItsCampaignLookup()
    {
        TheApp_GivesEveryWriterTheRealAnnouncer();
        TheApp_GivesUserAdministrationItsCampaignLookup();
    }

    private static void TheApp_GivesEveryWriterTheRealAnnouncer()
    {
        using var root = Build();
        using var scope = root.CreateScope();
        using var _ = new AssertionScope();
        foreach (var writer in Writers)
        {
            var instance = scope.ServiceProvider.GetRequiredService(writer);

            // A repository that saves through the shared steps holds the announcer inside its CampaignWriter.
            var held = HeldOf<ILiveAnnouncer>(HeldOf<CampaignWriter>(instance) ?? instance);

            held.Should().NotBeNull($"{writer.Name} must hold an announcer, or its saves announce to nobody");
            held.Should().BeSameAs(root.GetRequiredService<ILiveAnnouncer>(), $"writer {writer.Name}");
            held.Should().BeOfType<LiveAnnouncer>($"writer {writer.Name}");
        }
    }

    private static void TheApp_GivesUserAdministrationItsCampaignLookup()
    {
        using var root = Build();
        using var scope = root.CreateScope();
        var admin = scope.ServiceProvider.GetRequiredService<UserAdminService>();

        HeldOf<UserCampaignLookup>(admin).Should().BeSameAs(root.GetRequiredService<UserCampaignLookup>());
    }
}
