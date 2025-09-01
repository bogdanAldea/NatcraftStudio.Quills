using NatcraftStudio.Identity.Domain.Players;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Identity.Domain.Accounts;

public class Account : IEntity<AccountId>
{
    private readonly List<Player> _players = new();

    public Account() { }

    private Account(AccountBuildModel model)
    {
        Id = new AccountId(Guid.NewGuid());
        IdentityId = model.IdentityId;
        Email = model.Email;
        FirstName = model.FirstName;
        LastName = model.LastName;
        Fullname = $"{model.FirstName} {model.LastName}";
        Initials = model.LastName != null ? $"{model.FirstName[0]} {model.LastName[0]}" : string.Empty;
    }
    
    public AccountId Id { get; init; }
    
    public IdentityId IdentityId { get; init; }

    public string Email { get; private set; } = null!;
    
    public string FirstName { get; private set; } = null!;
    
    public string? LastName { get; private set; }
    
    public string Fullname { get; private set; } = null!;
    
    public string Initials { get; private set; } = null!;
    
    public IReadOnlyList<Player> Players => _players;

    public static async Task<Account> Create(AccountBuildModel model, CancellationToken cancellationToken)
    {
        var account = new Account(model);
        return account;
    }
    
}