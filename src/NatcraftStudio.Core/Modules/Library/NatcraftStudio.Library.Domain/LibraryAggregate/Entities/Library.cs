using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.LibraryAggregate.BuildModels;
using NatcraftStudio.Library.Domain.LibraryAggregate.Enums;

namespace NatcraftStudio.Library.Domain.LibraryAggregate.Entities;

public class Library : AggregateRoot, IEntity<LibraryId>
{
    private readonly List<Folder> _folders = new();
    
    public static EnumVerbose<PrivacyCode>[] PrivacyCodes =>
    [
        new EnumVerbose<PrivacyCode>() { Name = "Private", Value = PrivacyCode.Private },
        new EnumVerbose<PrivacyCode>() { Name = "Public", Value = PrivacyCode.Public },
    ];

    public static EnumVerbose<PublicationCode>[] PublicationCodes =>
    [
        new EnumVerbose<PublicationCode>() { Name = "To Draft", Value = PublicationCode.ToDraft },
        new EnumVerbose<PublicationCode>() { Name = "To Published", Value = PublicationCode.ToPublished },
    ];
    
    public LibraryId Id { get; init; }

    public CampaignId CampaignId { get; init; }

    public PrivacyCode PrivacyCode { get; private set; }

    public PublicationCode PublicationCode { get; private set; }

    public string Name { get; private set; } = null!;

    public IReadOnlyCollection<Folder> Folders => _folders;

    public static Library Create(LibraryBuildModel model)
    {
        var library = new Library
        {
            Id = new LibraryId(Guid.NewGuid()),
            CampaignId = model.CampaignId,
            Name = model.Name,
            PrivacyCode = model.PrivacyCode,
            PublicationCode = model.PublicationCode,
        };
        
        return library;
    }
}