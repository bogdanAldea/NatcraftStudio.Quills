using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;

namespace NatcraftStudio.Catalog.Dal.Contexts;

public class CatalogUnitOfWork : BaseUnitOfWork, ICatalogUnitOfWork
{
    public CatalogUnitOfWork(CatalogDbContext context) : base(context)
    {
    }
}