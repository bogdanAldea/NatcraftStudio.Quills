using System.Security.Claims;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Core.Api.Services.UserSession;

public class UserSessionService : IUserSessionService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    public UserSessionService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    
    public string GetLogInIdentity()
    {
        var claims = _httpContextAccessor.HttpContext!.User.Claims;
        return claims.SingleOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)!.Value;
    }

    public string GetEmail()
    {
        var claims = _httpContextAccessor.HttpContext!.User.Claims;
        return claims.SingleOrDefault(claim => claim.Type == "https://api.quills.natcraftstudio.com/email")!.Value;
    }

    public string GetName()
    {
        var claims = _httpContextAccessor.HttpContext!.User.Claims.ToList();
        var givenName =  claims.SingleOrDefault(claim => claim.Type == ClaimTypes.GivenName)!.Value;
        var surname = claims.SingleOrDefault(claim => claim.Type == ClaimTypes.Surname)!.Value;
        
        return $"{givenName} {surname}";
    }

    public IReadOnlyCollection<Claim> GetClaims()
    {
        var claims = _httpContextAccessor.HttpContext!.User.Claims;
        return claims.ToList().AsReadOnly();
    }
}