using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record CampaignResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Synopsis { get; init; }
    public required string Tags { get; init; }
    public required string PictureUrl { get; set; }
    public required IntVerbose Mode { get; init; }
    public required IntVerbose Publication { get; init; }
    public required IntVerbose Activity { get; init; }
    public required IReadOnlyCollection<MemberResponse> Members { get; set; }
}