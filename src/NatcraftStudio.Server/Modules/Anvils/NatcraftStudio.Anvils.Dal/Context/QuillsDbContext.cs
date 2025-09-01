using NatcraftStudio.Anvils.Application.Abstractions.Context;
using NatcraftStudio.SharedKernel.DataAccess.AbstractContexts;

namespace NatcraftStudio.Anvils.Dal.Context;

public class QuillsDbContext : AbstractDbContext, IAnvilsDbContext
{
    protected override string Schema => "NatcraftStudio.Anvils";
}