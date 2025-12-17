using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Domain.Libraries.Entities;

public class Library : AggregateRoot, IEntity<LibraryId>
{
    private readonly List<LibraryPermission> _permissions = new();
    private readonly List<AllowedAsset> _allowedAssets = new();
    
    public static EnumVerbose<LibraryPrivacyCode>[] PrivacyCodes =>
    [
        new EnumVerbose<LibraryPrivacyCode>() { Name = "Private", Value = LibraryPrivacyCode.Private },
        new EnumVerbose<LibraryPrivacyCode>() { Name = "Public", Value = LibraryPrivacyCode.Public },
    ];

    public static EnumVerbose<LibraryPublicationCode>[] PublicationCodes =>
    [
        new EnumVerbose<LibraryPublicationCode>() { Name = "To Draft", Value = LibraryPublicationCode.ToDraft },
        new EnumVerbose<LibraryPublicationCode>() { Name = "To Published", Value = LibraryPublicationCode.ToPublished },
    ];
    
    public static EnumVerbose<LibraryActivityCode>[] ActivityCodes =>
    [
        new EnumVerbose<LibraryActivityCode>() { Name = "Active", Value = LibraryActivityCode.Active },
        new EnumVerbose<LibraryActivityCode>() { Name = "Deleted", Value = LibraryActivityCode.Deleted },
    ];
    
    public static readonly EnumVerbose<LibraryPermissionCode>[] PermissionCodes =
    [
        new EnumVerbose<LibraryPermissionCode> { Name = "Can Read", Value = LibraryPermissionCode.CanRead },
        new EnumVerbose<LibraryPermissionCode> { Name = "Can Write", Value = LibraryPermissionCode.CanWrite },
        new EnumVerbose<LibraryPermissionCode> { Name = "Can Delete", Value = LibraryPermissionCode.CanDelete },
    ];
    
    public LibraryId Id { get; init; }

    public CampaignId CampaignId { get; init; }

    public UserIdentityId CreatedByUser { get; init; }

    public LibraryPrivacyCode LibraryPrivacyCode { get; private set; }

    public LibraryPublicationCode LibraryPublicationCode { get; private set; }

    public LibraryActivityCode ActivityCode { get; private set; }

    public string Name { get; private set; } = null!;

    public IReadOnlyCollection<LibraryPermission> Permissions => _permissions;

    public IReadOnlyCollection<AllowedAsset> AllowedAssets => _allowedAssets;

    public static Library Create(LibraryBuildModel model)
    {
        var library = new Library
        {
            Id = new LibraryId(Guid.NewGuid()),
            CampaignId = model.CampaignId,
            CreatedByUser = model.CreatedByUser,
            Name = model.Name,
            LibraryPrivacyCode = model.LibraryPrivacyCode,
            LibraryPublicationCode = model.LibraryPublicationCode,
        };

        var allowedAssets = model.AllowedAssets
            .Select(allowed => new AllowedAsset
            {
                LibraryId = library.Id,
                AssetCode = allowed.AssetCode,
            });
        
        library._allowedAssets.Clear();
        library._allowedAssets.AddRange(allowedAssets);
        
        return library;
    }

    public Library Update(LibraryBuildModel model)
    {
        if (ActivityCode == LibraryActivityCode.Deleted)
            throw new DomainInvariantException("Cannot update a deleted library.");
        
        if (LibraryPublicationCode == LibraryPublicationCode.ToPublished && model.LibraryPublicationCode == LibraryPublicationCode.ToDraft)
            throw new DomainInvariantException("Cannot draft a published library.");
        
        Name = model.Name;
        LibraryPrivacyCode = model.LibraryPrivacyCode;
        LibraryPublicationCode = model.LibraryPublicationCode;
        
        var allowedAssets = model.AllowedAssets
            .Select(allowed => new AllowedAsset
            {
                LibraryId = Id,
                AssetCode = allowed.AssetCode,
            });
        
        _allowedAssets.Clear();
        _allowedAssets.AddRange(allowedAssets);
        
        return this;
    }

    public void ChangeActivityCode(LibraryActivityCode activityCode)
    {
        ActivityCode = activityCode;
    }
}