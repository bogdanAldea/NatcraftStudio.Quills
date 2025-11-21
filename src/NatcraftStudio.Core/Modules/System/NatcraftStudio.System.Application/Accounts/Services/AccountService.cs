using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.System.Application.__Common;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Contracts.Accounts.Services;
using NatcraftStudio.System.Domain.__Common.Identifiers;
using NatcraftStudio.System.Domain.Accounts.Entities;
using NatcraftStudio.System.Domain.Accounts.Repositories;

namespace NatcraftStudio.System.Application.Accounts.Services;

public class AccountService : IAccountService
{
    private readonly ISystemDbContext _systemDbContext;
    private readonly IAccountRepository _accountRepository;
    private readonly ISystemUnitOfWork _systemUnitOfWork;
    private readonly IUserSessionService _userSessionService;

    public AccountService(
        IAccountRepository accountRepository, 
        ISystemUnitOfWork systemUnitOfWork, 
        IUserSessionService userSessionService,
        ISystemDbContext systemDbContext)
    {
        _accountRepository = accountRepository;
        _systemUnitOfWork = systemUnitOfWork;
        _userSessionService = userSessionService;
        _systemDbContext = systemDbContext;
    }

    public async Task<Result<bool>> VerifyAccountFirstLoginAsync(CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

            var account = await _systemDbContext.Accounts
                .AsNoTracking()
                .SingleOrDefaultAsync(account => account.UserIdentityId == identityId, cancellationToken);
            
            var hasFirstLogin = account?.HasFirstLogin ?? false;
            
            return Result<bool>.Success(
                Payload<bool>.Create(hasFirstLogin, "Checked account first login successfully"));
        }
        catch (Exception e)
        {
            return Result<bool>.Failure(Error.InternalServerError(e.Message));
        }
    }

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

    public async Task<Result<AccountResponse?>> GetAccountAsync(CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

            var account = await _systemDbContext.Accounts
                .AsNoTracking()
                .SingleOrDefaultAsync(account => account.UserIdentityId == identityId, cancellationToken);
            
            var response = account != null ? new AccountResponse
            {
                Id = account.Id.Value,
                UserIdentityId = account.UserIdentityId.Value,
                FirstName = account.FirstName,
                LastName = account.LastName,
                Email = account.Email,
                Initials = account.Initials,
            } : null;
            
            return Result<AccountResponse?>.Success(
                Payload<AccountResponse?>.Create(response, "Account created successfully."));
        }
        catch (Exception e)
        {
            return Result<AccountResponse?>.Failure(Error.InternalServerError(e.Message));
        }
    }

    public async Task<Result<IReadOnlyCollection<AccountResponse>>> GetAccountsByIdentityIdsAsync(AccountsRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var identityIds = request.IdentityIds
                .Select(id => new UserIdentityId(id))
                .ToList();

            var accounts = await _systemDbContext.Accounts
                .Where(account => identityIds.Contains(account.UserIdentityId))
                .Select(account => new AccountResponse
                {
                    Id = account.Id.Value,
                    UserIdentityId = account.UserIdentityId.Value,
                    FirstName = account.FirstName,
                    LastName = account.LastName,
                    Email = account.Email,
                    Initials = account.Initials,
                }).ToListAsync(cancellationToken);
            
            return Result<IReadOnlyCollection<AccountResponse>>.Success(
                Payload<IReadOnlyCollection<AccountResponse>>.Create(accounts, ""));
        }
        catch (Exception e)
        {
            return Result<IReadOnlyCollection<AccountResponse>>.Failure(
                Error.InternalServerError(e.Message));
        }
    }

    public async Task<Result<AccountResponse>> CreateAccountAsync(
        AccountRequest accountRequest,
        CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());
            var email = _userSessionService.GetEmail();
            
            var account = Account.Create(identityId, accountRequest.FirstName, accountRequest.LastName, email);

            _accountRepository.CreateAccount(account);
            await _systemUnitOfWork.SaveChangesAsync(cancellationToken);

            var response = new AccountResponse
            {
                Id = account.Id.Value,
                UserIdentityId = account.UserIdentityId.Value,
                FirstName = account.FirstName,
                LastName = account.LastName,
                Email = account.Email,
                Initials = account.Initials,
            };
            
            return Result<AccountResponse>.Success(
                Payload<AccountResponse>.Create(response, "Account created successfully."));
        }
        catch (Exception e)
        {
            return Result<AccountResponse>.Failure(
                Error.InternalServerError(e.Message));
        }
    }
}