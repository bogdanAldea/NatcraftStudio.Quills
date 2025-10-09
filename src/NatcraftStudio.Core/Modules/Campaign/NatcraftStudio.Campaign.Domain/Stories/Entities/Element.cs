using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Campaign.Domain.Stories.Entities;

public class Element : IEntity<ElementId>
{
    private readonly List<Tag> _tags = new();
    
    public ElementId Id { get; init; }

    public StoryId StoryId { get; init; }

    public string Title { get; private set; } = null!;

    public string Type { get; private set; } = null!;

    public IReadOnlyCollection<Tag> Tags => _tags;
}