using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record CacheCampaignProfileRequest : BaseProgressRequest
{
    public required string Title { get; init; }
    public required string Synopsys { get; init; }
    public required IntVerbose Mode { get; init; }
    public required IntVerbose Publication { get; init; }

    public required IntVerbose MemberRoleCode { get; init; }
    public required IReadOnlyCollection<string> Themes { get; init; }
}