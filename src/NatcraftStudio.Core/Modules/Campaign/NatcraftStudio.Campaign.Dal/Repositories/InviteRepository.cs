using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Invites.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NatcraftStudio.Campaign.Dal.Repositories;
public class InviteRepository : IInviteRepository
{
    public Task<Invite> CreateInviteAsync(Invite invite, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
