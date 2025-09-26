using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Aggregates.LIbraries;

public class Folder : IEntity<FolderId>
{
    private readonly List<Item> _items = new();
    
    public FolderId Id { get; init; }

    public IReadOnlyCollection<Item> Item => _items;
}