using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Story.Domain.Common;

namespace NatcraftStudio.Story.Domain.Entities;

public class Story : AggregateRoot<StoryId>
{
    private readonly List<Element> _elements = new();
    private readonly List<Edge> _edges = new();

    private Dictionary<Guid, Element> _elementsByIdLookups = new();
    private Dictionary<Guid, List<Edge>> _edgesBySourceElementIdLookups = new();
    private Dictionary<Guid, List<Edge>> _edgesByTargetElementIdLookups = new();
    
    public IReadOnlyList<Element> Elements => _elements;
    public IReadOnlyList<Edge> Edges => _edges;

    public string Title { get; private set; } = null!;
}