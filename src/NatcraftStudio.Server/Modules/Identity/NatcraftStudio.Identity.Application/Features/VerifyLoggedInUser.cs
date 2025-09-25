using System.Security.Claims;
using NatcraftStudio.Identity.Application.Contracts.Accounts;
using NatcraftStudio.Identity.Application.Interfaces.Context;
using NatcraftStudio.Identity.Application.Interfaces.Converters;
using NatcraftStudio.Identity.Domain.Accounts;
using NatcraftStudio.Identity.Domain.Common;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Identity.Application.Features;

public record VerifyLoggedInUserCommand : IBaseCommand<AccountResponse>;

public class VerifyLoggedInUserHandler : IBaseCommandHandler<VerifyLoggedInUserCommand, AccountResponse>
{
    private readonly IIdentityDbContext _context;
    private readonly IIdentityConverter _converter;
    private readonly IUserSessionService _userSessionService;

    public VerifyLoggedInUserHandler(
        IIdentityDbContext context, 
        IUserSessionService userSessionService, 
        IIdentityConverter converter)
    {
        _context = context;
        _userSessionService = userSessionService;
        _converter = converter;
    }

    public async Task<Result<AccountResponse>> Handle(VerifyLoggedInUserCommand request, CancellationToken cancellationToken)
    {
        string loginIdentity = _userSessionService.GetLogInIdentity();
        
        Account? potentialExistingUserAccount = await _context.GetAccountByLoginId(loginIdentity, cancellationToken);

        if (potentialExistingUserAccount is not null)
        {
            AccountResponse mapped = _converter.FromDomain(potentialExistingUserAccount);
            
            return Result<AccountResponse>.Success(mapped);
        }

        try
        {
            IReadOnlyCollection<Claim> claims = _userSessionService.GetClaims();
            
            var identity = claims.SingleOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)!.Value;
            var email = claims.SingleOrDefault(claim => claim.Type == "https://api.quills.natcraftstudio.com/email")!.Value;

            var accountBuildData = new AccountBuildModel
            {
                IdentityId = new IdentityId(identity),
                Email = email,
                FirstName = "First",
                LastName = "Last",
            };
            
            var newAccount = await Account.Create(accountBuildData, cancellationToken);
            
            await _context.CreateNewAccount(newAccount, cancellationToken);
            
            AccountResponse mapped = _converter.FromDomain(newAccount);
            
            return Result<AccountResponse>.Success(mapped);
        }
        catch (Exception exception)
        {
            return Result<AccountResponse>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }
}