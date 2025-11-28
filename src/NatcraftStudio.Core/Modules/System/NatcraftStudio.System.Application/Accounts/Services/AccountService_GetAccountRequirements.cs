using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.System.Contracts.Accounts.Responses;

namespace NatcraftStudio.System.Application.Accounts.Services;

public partial class AccountService
{
    public async Task<Result<AccountRequirementResponse>> GetAccountRequirementAsync(CancellationToken cancellationToken)
    {
        var requirement = new AccountRequirementResponse
        {
            FirstName = new StringPropertyRequirement()
                .Required("First name is required")
                .WithMinimumLength(2, "First name too short")
                .WithMaximumLength(100, "First name too long"),
   
            LastName = new StringPropertyRequirement()
                .Required("Last name is required")
                .WithMinimumLength(2, "Last name too short")
                .WithMaximumLength(100, "Last name too long")
        };
        
        return await Task.FromResult(Result<AccountRequirementResponse>.Success(
            Payload<AccountRequirementResponse>.Create(requirement, "")));
    }
}