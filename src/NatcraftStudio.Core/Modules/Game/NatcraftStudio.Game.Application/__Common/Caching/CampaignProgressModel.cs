using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.__Common.Caching;

public record CampaignProgressModel : BaseProgressModel<CampaignCreationStepCode>
{
    public string? Title { get; set; }
    
    public string? Synopsys { get; set; }
    
    public BlobResult? Picture { get; set; }

    public IReadOnlyCollection<string> Tags { get; set; }
    
    public EnumVerbose<ModeCode>? Mode { get; set; }
    
    public EnumVerbose<PublicationCode>? Publication { get; set; }

    public EnumVerbose<MemberRoleCode>? MemberRoleCode { get; set; }
}