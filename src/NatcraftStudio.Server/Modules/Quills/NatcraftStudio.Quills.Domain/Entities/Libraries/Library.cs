using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Entities.Artefacts;
using NatcraftStudio.Quills.Domain.Entities.Characters;
using NatcraftStudio.Quills.Domain.Entities.Factions;
using NatcraftStudio.Quills.Domain.Entities.Locations;
using NatcraftStudio.Quills.Domain.Enums.Libraries;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Libraries;

public class Library : AggregateRoot<LibraryId>
{
    private readonly List<Artefact> _artefacts = new List<Artefact>();
    private readonly List<Character> _characters = new List<Character>();
    private readonly List<Faction> _factions = new List<Faction>();
    private readonly List<Location> _locations = new List<Location>();
    
    public readonly EnumVerbose<LibraryPublicationCode>[] PublicationOptions =
    [
        new EnumVerbose<LibraryPublicationCode> { Name = "Published", Value = LibraryPublicationCode.Published },
        new EnumVerbose<LibraryPublicationCode> { Name = "Draft", Value = LibraryPublicationCode.Draft },
    ];
    
    public CampaignId CampaignId { get; init; }

    public string Name { get; private set; } = null!;

    public LibraryPublicationCode PublicationCode { get; private set; }

    public IReadOnlyCollection<Artefact> Artefacts => _artefacts;

    public IReadOnlyCollection<Character> Characters => _characters;

    public IReadOnlyCollection<Faction> Factions => _factions;

    public IReadOnlyCollection<Location> Locations => _locations;
}