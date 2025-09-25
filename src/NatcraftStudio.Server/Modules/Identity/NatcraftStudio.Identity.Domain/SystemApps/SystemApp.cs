using NatcraftStudio.SharedKernel.Core.Base;
using SystemAppId = NatcraftStudio.Identity.Domain.Common.SystemAppId;

namespace NatcraftStudio.Identity.Domain.SystemApps;

public class SystemApp : IEntity<SystemAppId>
{
    public static readonly SystemApp[] SystemApps =
    [
        new()
        {
            Id = new SystemAppId(new Guid("e328a2e2-435e-41dc-888f-d72f11bf9661")), 
            Code = SystemAppCode.Quills, 
            Title = "Quills"
        },
        
        new()
        {
            Id = new SystemAppId(new Guid("6129eddb-6007-4cac-8cd5-6f3bd4bc95b3")), 
            Code = SystemAppCode.Anvils, 
            Title = "Anvils"
        },
        
        new()
        {
            Id = new SystemAppId(new Guid("65e38135-00b0-42e2-839b-3ce350b26a99")), 
            Code = SystemAppCode.Codex, 
            Title = "Codex"
        }
    ];
    
    public SystemAppId Id { get; init; }

    public SystemAppCode Code { get; init; }

    public string Title { get; init; } = null!;

    public static SystemApp SystemAppFromCode(SystemAppCode code)
        => SystemApps.Single(app => app.Code == code);
    
    public static SystemAppId SystemAppIdFromCode(SystemAppCode code)
        => SystemApps.Single(app => app.Code == code).Id;
    
}