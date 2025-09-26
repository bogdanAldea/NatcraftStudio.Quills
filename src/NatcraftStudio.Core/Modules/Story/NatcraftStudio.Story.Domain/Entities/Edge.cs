using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Story.Domain.Common;
using NatcraftStudio.Story.Domain.Enums;

namespace NatcraftStudio.Story.Domain.Entities;

public class Edge : IEntity<EdgeId>
{
    public EdgeId Id { get; init; }

    public StoryId StoryId { get; init; }

    public ElementId ToElementId { get; private set; }

    public ElementId FromElementId { get; private set; }

    public EdgeCode EdgeCode { get; private set; }
}