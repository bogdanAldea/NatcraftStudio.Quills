using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Stories.Enums;

namespace NatcraftStudio.Game.Domain.Stories.Entities;

public class Edge : IEntity<EdgeId>
{
    public EdgeId Id { get; init; }

    public StoryId StoryId { get; init; }

    public ElementId ToElementId { get; private set; }

    public ElementId FromElementId { get; private set; }

    public EdgeCode EdgeCode { get; private set; }
}