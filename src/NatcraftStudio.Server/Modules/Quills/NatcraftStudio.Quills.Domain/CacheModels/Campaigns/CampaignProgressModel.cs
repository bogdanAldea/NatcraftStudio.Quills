using NatcraftStudio.Quills.Domain.BuildModel.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Contracts;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Domain.CacheModels.Campaigns;

public record CampaignProgressModel : BaseProgressModel<CampaignStepCode>, ICampaignBuildModel
{
    public string Title { get; set; }
    
    public string? Synopsys { get; set; }
    
    public PreparedBlob? Picture { get; set; }

    public IReadOnlyCollection<string>? Tags { get; set; }
    
    public EnumVerbose<CampaignModeCode>? Mode { get; set; }
    
    public EnumVerbose<PublicationSettingCode>? Publication { get; set; }
};