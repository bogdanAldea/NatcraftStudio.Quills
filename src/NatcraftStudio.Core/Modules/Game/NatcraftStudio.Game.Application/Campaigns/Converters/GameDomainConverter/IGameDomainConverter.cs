using NatcraftStudio.Game.Application.Campaigns.Converters.CampaignConverter;
using NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;
using NatcraftStudio.Game.Application.Campaigns.Converters.MemberConverter;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.GameDomainConverter;

public interface IGameDomainConverter : ICampaignConverter, IInviteConverter, IMemberConverter
{
    
}