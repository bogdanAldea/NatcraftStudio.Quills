using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Entities.Folders;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Aggregates.Libraries;

public class Library : AggregateRoot<LibraryId>
{
    private readonly List<Folder> _folders = new();

    public CampaignId CampaignId { get; set; }

    public IReadOnlyCollection<Folder> Folders => _folders;
}