using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.System.Domain.__Common.Identifiers;

namespace NatcraftStudio.System.Domain.Accounts.Entities;

public class Account : IEntity<AccountId>
{
    public AccountId Id { get; init; }
    public UserIdentityId UserIdentityId { get; init; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Initials { get; private set; } = null!;
    public string Email { get; private set; } = null!;
}