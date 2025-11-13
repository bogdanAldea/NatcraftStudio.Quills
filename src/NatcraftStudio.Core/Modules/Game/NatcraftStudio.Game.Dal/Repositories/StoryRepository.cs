using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Domain.Stories.Repositories;

namespace NatcraftStudio.Game.Dal.Repositories;

public class StoryRepository : BaseRepository, IStoryRepository
{
    public StoryRepository(IGameDbContext context) : base(context)
    {
    }
}