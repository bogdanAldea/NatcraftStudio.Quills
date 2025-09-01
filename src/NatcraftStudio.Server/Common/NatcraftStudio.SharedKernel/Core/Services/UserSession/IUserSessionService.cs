using System.Security.Claims;

namespace NatcraftStudio.SharedKernel.Core.Services.UserSession;

public interface IUserSessionService
{
    string GetLogInIdentity();
    string GetEmail();
    string GetName();
    IReadOnlyCollection<Claim> GetClaims(); 
}