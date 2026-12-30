using DndMcpAICsharpFun.Domain;

using Microsoft.AspNetCore.Components;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

// The campaign pages under Cosmere's own addresses. They are types of their own, so going from one game's page to the
// other's makes a new page instead of keeping the lists of the first.

[Route("/cosmere/campaigns")]
public sealed class CosmereCampaignList : Campaigns
{
    protected override GameSystem Game => GameSystem.Cosmere;
}

[Route("/cosmere/campaigns/{Id:long}")]
public sealed class CosmereCampaignDetail : CampaignDetail
{
    protected override GameSystem Game => GameSystem.Cosmere;
}

[Route("/cosmere/campaigns/{Id:long}/table")]
public sealed class CosmereCampaignTable : CampaignTable
{
    protected override GameSystem Game => GameSystem.Cosmere;
}