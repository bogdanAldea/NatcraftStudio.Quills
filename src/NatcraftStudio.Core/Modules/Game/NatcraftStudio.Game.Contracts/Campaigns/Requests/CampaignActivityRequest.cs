using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record CampaignActivityRequest
{
    public required IntVerbose Activity { get; init; }
}