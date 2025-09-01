using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Campaigns;

public record CampaignSettings : BaseSettings
{
    public static EnumVerbose<CampaignModeCode>[] CampaignModes =>
    [
        new EnumVerbose<CampaignModeCode> { Name = "Single Mode", Value = CampaignModeCode.SingleMode },
        new EnumVerbose<CampaignModeCode> { Name = "Multi Mode", Value = CampaignModeCode.MultiMode },
        new EnumVerbose<CampaignModeCode> { Name = "Campaign Mode", Value = CampaignModeCode.CampaignMode },
    ]; 
    
    public static EnumVerbose<CampaignCompletionCode>[] CampaignCompletions =>
    [
        new EnumVerbose<CampaignCompletionCode> { Name = "In Progress", Value = CampaignCompletionCode.InProgress },
        new EnumVerbose<CampaignCompletionCode> { Name = "Completed", Value = CampaignCompletionCode.Completed },
        new EnumVerbose<CampaignCompletionCode> { Name = "Cancelled", Value = CampaignCompletionCode.Cancelled },
    ]; 
    
    public CampaignCompletionCode Completion { get; init; }
    public CampaignModeCode Mode { get; set; }
}