using NatcraftStudio.Game.Domain.Invites.Entities;

namespace NatcraftStudio.Game.Domain.Invites.Repositories;

public interface IInviteRepository
{
    Invite CreateInvite(Invite invite);
    Invite UpdateInvite(Invite invite);
}
