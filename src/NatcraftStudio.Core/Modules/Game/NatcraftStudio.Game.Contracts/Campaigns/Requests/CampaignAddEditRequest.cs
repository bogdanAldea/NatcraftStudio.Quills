using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.Game.Contracts.Campaigns.Dtos;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record CampaignAddEditRequest
{
    public required BaseRequest BaseRequest { get; init; }
    public required CampaignRequest Campaign { get; init; }
}