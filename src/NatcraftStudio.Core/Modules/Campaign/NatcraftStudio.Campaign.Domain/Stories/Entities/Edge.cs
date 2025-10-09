using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Stories.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Campaign.Domain.Stories.Entities;

public class Edge : IEntity<EdgeId>
{
    public EdgeId Id { get; init; }

    public StoryId StoryId { get; init; }

    public ElementId ToElementId { get; private set; }

    public ElementId FromElementId { get; private set; }

    public EdgeCode EdgeCode { get; private set; }
}