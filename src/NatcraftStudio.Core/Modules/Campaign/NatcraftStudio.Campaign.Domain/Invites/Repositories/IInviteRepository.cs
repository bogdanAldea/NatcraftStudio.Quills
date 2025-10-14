using NatcraftStudio.Campaign.Domain.Invites.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NatcraftStudio.Campaign.Domain.Invites.Repositories;
public interface IInviteRepository
{
    Invite CreateInvite(Invite invite);

}
