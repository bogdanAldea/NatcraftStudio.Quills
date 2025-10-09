using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage;

namespace NatcraftStudio.Campaign.Application.Caching;

public record CampaignProgressModel : BaseProgressModel<CreationStepCode>
{
    public string? Title { get; set; }
    
    public string? Synopsys { get; set; }
    
    public BlobResult? Picture { get; set; }

    public List<string> Tags { get; set; } = new();
    
    public EnumVerbose<ModeCode>? Mode { get; set; }
    
    public EnumVerbose<PublicationCode>? Publication { get; set; }

    public CampaignCacheResponse ToResponse()
    {
        return new CampaignCacheResponse
        {
            SessionId = SessionId,
            Title = Title,
            Synopsys = Synopsys,
            Picture = Picture?.Url,
            Tags = Tags,
            Mode = null,
            Publication = null
        };
    }

    public CampaignBuildModel ToModel()
    {
        return new CampaignBuildModel
        {
            Title = Title ?? throw new DomainException(),
            Synopsis = Synopsys,
            Tags = Tags,
            Mode = Mode?.Value ?? throw new DomainException(),
            Publication = Publication?.Value ?? throw new DomainException(),
            PictureUrl = Picture?.Url ?? throw new DomainException(),
        };
    }
};