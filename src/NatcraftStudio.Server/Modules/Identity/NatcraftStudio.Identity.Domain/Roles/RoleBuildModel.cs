using NatcraftStudio.Identity.Domain.SystemApps;

namespace NatcraftStudio.Identity.Domain.Roles;

public record RoleBuildModel
{
    public RoleCode Code { get; init; }
    public SystemAppCode AppCode { get; set; }
}