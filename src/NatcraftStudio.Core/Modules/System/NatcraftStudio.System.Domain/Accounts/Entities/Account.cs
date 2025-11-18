using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.System.Domain.__Common.Identifiers;

namespace NatcraftStudio.System.Domain.Accounts.Entities;

public class Account : IEntity<AccountId>
{
    public AccountId Id { get; init; }
    public UserIdentityId UserIdentityId { get; init; }
    public bool HasFirstLogin { get; set; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Initials { get; private set; } = null!;
    public string Email { get; private set; } = null!;

    public static Account Create(
        UserIdentityId userIdentityId,
        string firstName,
        string lastName,
        string email)
    {
        return new Account
        {
            Id = new AccountId(Guid.NewGuid()),
            UserIdentityId = userIdentityId,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Initials = $"{firstName[0]}{lastName[0]}",
            HasFirstLogin = true
        };
    }
}