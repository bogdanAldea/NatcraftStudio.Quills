using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Story.Application.Interfaces.DbContexts;
using NatcraftStudio.Story.Domain.Entities;

namespace NatcraftStudio.Story.Dal.Contexts;

public class StoryDbContext : AbstractDbContext, IStoryDbContext
{
    protected override string Schema => "StoryDomain";

    public DbSet<Domain.Entities.Story> Stories { get; set; }

    public DbSet<Element> Elements { get; set; }

    public DbSet<Edge> Edges { get; set; }
}