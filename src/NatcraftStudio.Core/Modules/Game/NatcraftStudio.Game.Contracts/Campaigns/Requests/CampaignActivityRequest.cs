using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record CampaignActivityRequest
{
    public required BaseRequest BaseRequest { get; init; }
    public required IntVerbose Activity { get; init; }
}