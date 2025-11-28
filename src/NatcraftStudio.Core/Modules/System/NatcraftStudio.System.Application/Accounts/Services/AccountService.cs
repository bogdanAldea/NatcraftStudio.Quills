using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.System.Application.__Common;
using NatcraftStudio.System.Application.Accounts.Converters;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Contracts.Accounts.Services;
using NatcraftStudio.System.Domain.__Common.Identifiers;
using NatcraftStudio.System.Domain.Accounts.Entities;
using NatcraftStudio.System.Domain.Accounts.Repositories;

namespace NatcraftStudio.System.Application.Accounts.Services;

public partial class AccountService : IAccountService
{
    private readonly ISystemDbContext _systemDbContext;
    private readonly IAccountRepository _accountRepository;
    private readonly IAccountConverter _accountConverter;
    private readonly ISystemUnitOfWork _systemUnitOfWork;
    private readonly IUserSessionService _userSessionService;

    public AccountService(
        IAccountRepository accountRepository,
        IAccountConverter accountConverter,
        ISystemUnitOfWork systemUnitOfWork, 
        IUserSessionService userSessionService,
        ISystemDbContext systemDbContext)
    {
        _accountRepository = accountRepository;
        _systemUnitOfWork = systemUnitOfWork;
        _userSessionService = userSessionService;
        _systemDbContext = systemDbContext;
        _accountConverter = accountConverter;
    }
}