using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Notes;

public class Note : AggregateRoot<NoteId>
{
    private readonly List<Mention> _mentions = new List<Mention>();

    public string Title { get; private set; } = null!;

    public string Text { get; private set; } = null!;

    public IReadOnlyCollection<Mention> Mentions => _mentions;
}