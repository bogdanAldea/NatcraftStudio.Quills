using FastEndpoints;

namespace NatcraftStudio.System.Endpoints.Accounts.Groups;

public sealed class AccountGroup : Group
{
    public AccountGroup()
    {
        Configure("/accounts/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Accounts");
        });
    }
}