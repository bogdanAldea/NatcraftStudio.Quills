using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Entities;

namespace NatcraftStudio.Campaign.Dal.Contexts;

public partial class CampaignDbContext
{
    public async Task<IQueryable<Invite>> GetInvitesOfUserAsync(string userEmail, CancellationToken cancellationToken)
    {
        var invites = Invites
            .Where(invite => invite.InvitedPersonEmail == userEmail)
            .AsQueryable();

        return invites;
    }

    public Task<Invite?> GetInviteByIdAsync(InviteId id, CancellationToken cancellationToken)
    {
        return Invites
            .SingleOrDefaultAsync(invite => invite.Id == id, cancellationToken);
    }

    public async Task<Invite> CreateInviteAsync(Invite invite, CancellationToken cancellationToken)
    {
        var result =  await Invites.AddAsync(invite, cancellationToken);
        await SaveAsync(cancellationToken);
        
        return result.Entity;
    }
}