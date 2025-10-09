using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Application.Contracts.Invites.Responses;

public record InviteResponse
{
    public required Guid InviteId { get; init; }
    
    public required Guid CampaignId { get; init; }

    public required string CampaignTitle { get; init; }

    public required IntVerbose Status { get; init; }
}