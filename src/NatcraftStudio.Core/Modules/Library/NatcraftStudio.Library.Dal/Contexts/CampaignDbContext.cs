using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Library.Application.Interfaces.Contexts;

namespace NatcraftStudio.Library.Dal.Contexts;

public class LibraryDbContext : AbstractDbContext, ILibraryDbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) 
        : base(options) { }
    
    protected override string Schema => "CampaignModule";
}