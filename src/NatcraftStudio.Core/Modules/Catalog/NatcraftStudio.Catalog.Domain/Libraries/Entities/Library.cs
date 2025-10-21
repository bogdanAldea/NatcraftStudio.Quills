using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Domain.Libraries.Entities;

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
    
    public static EnumVerbose<LibraryActivityCode>[] ActivityCodes =>
    [
        new EnumVerbose<LibraryActivityCode>() { Name = "Active", Value = LibraryActivityCode.Active },
        new EnumVerbose<LibraryActivityCode>() { Name = "Deleted", Value = LibraryActivityCode.Deleted },
    ];
    
    public LibraryId Id { get; init; }

    public CampaignId CampaignId { get; init; }

    public PrivacyCode PrivacyCode { get; private set; }

    public PublicationCode PublicationCode { get; private set; }

    public LibraryActivityCode ActivityCode { get; private set; }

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

    public Library Update(LibraryBuildModel model)
    {
        Name = model.Name;
        PrivacyCode = model.PrivacyCode;
        PublicationCode = model.PublicationCode;
        
        return this;
    }
}