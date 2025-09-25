using NatcraftStudio.SharedKernel.Core.Base;
using RoleId = NatcraftStudio.Identity.Domain.Common.RoleId;

namespace NatcraftStudio.Identity.Domain.Roles;

public class Role : IEntity<RoleId>
{
    public static readonly Role[] Roles =
    [
        new Role
        {
            Id = new RoleId(new Guid("aa68a9c1-d9ed-4055-9ab7-ef2e08b8a88a")),
            Code = RoleCode.GameMaster
        },
        new Role
        {
            Id = new RoleId(new Guid("e1a0c1d7-e23c-421c-a986-933eb4dc4786")),
            Code = RoleCode.RegularPlayer
        }
    ];
    
    public RoleId Id { get; init; }
    
    public RoleCode Code { get; init; }
}