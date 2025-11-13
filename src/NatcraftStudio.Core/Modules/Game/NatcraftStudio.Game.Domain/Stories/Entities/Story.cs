using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Domain.Stories.Entities;

public class Story : AggregateRoot, IEntity<StoryId>
{
    private readonly List<Element> _elements = new();
    private readonly List<Edge> _edges = new();

    private Dictionary<Guid, Element> _elementsByIdLookups = new();
    private Dictionary<Guid, List<Edge>> _edgesBySourceElementIdLookups = new();
    private Dictionary<Guid, List<Edge>> _edgesByTargetElementIdLookups = new();
    
    public IReadOnlyList<Element> Elements => _elements;
    public IReadOnlyList<Edge> Edges => _edges;
    public StoryId Id { get; init; }
    public string Title { get; private set; } = null!;
}