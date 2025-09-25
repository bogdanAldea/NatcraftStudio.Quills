using NatcraftStudio.Quills.Domain.Common;

namespace NatcraftStudio.Quills.Domain.BuildModel.Invites;

public interface IInviteBuildModel
{
    public CampaignId CampaignId { get; init; }
    public string SendToEmail { get; init; }
}