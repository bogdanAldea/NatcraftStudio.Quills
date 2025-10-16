using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;

namespace NatcraftStudio.Catalog.Dal.Contexts;

public class CatalogUnitOfWork : UnitOfWork<ICatalogDbContext>
{
    public CatalogUnitOfWork(CatalogDbContext context) : base(context)
    {
    }
}