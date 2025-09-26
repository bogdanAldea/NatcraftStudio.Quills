using System.Security.Claims;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

public interface IUserSessionService
{
    string GetLogInIdentity();
    string GetEmail();
    IReadOnlyCollection<Claim> GetClaims(); 
}