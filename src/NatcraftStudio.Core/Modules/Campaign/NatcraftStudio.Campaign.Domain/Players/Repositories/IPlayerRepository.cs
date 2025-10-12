using NatcraftStudio.Campaign.Domain.Players.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NatcraftStudio.Campaign.Domain.Players.Repositories;
public interface IPlayerRepository
{
    Task<Player> CreatePlayerAsync(Player player, CancellationToken cancellationToken);
}
