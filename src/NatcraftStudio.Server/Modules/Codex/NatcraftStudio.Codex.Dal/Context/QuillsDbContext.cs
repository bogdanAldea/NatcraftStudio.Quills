using NatcraftStudio.Codex.Application.Abstractions.Context;
using NatcraftStudio.SharedKernel.DataAccess.AbstractContexts;

namespace NatcraftStudio.Codex.Dal.Context;

public class QuillsDbContext : AbstractDbContext, ICodexDbContext
{
    protected override string Schema => "NatcraftStudio.Codex";
}