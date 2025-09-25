using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;

namespace NatcraftStudio.Quills.Domain.BuildModel.Folders;

public interface IFolderBuildModel
{
    public CampaignId CampaignId { get; init; }
    public string Name { get; init; }
}