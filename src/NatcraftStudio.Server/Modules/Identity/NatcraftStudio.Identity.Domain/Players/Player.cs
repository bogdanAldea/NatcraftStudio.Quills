using NatcraftStudio.Identity.Domain.Accounts;
using NatcraftStudio.Identity.Domain.Roles;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Identity.Domain.Players;

public class Player : IEntity<PlayerId>
{
    public PlayerId Id { get; init; }
    
    public CampaignId CampaignId { get; set; }
    
    public AccountId AccountId { get; set; }
    
    public Account Account { get; set; } = null!;
    
    public RoleId RoleId { get; set; }
    
    public Role Role { get; set; } = null!;
}