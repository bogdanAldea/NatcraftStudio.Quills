using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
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
        if (ActivityCode == LibraryActivityCode.Deleted)
            throw new DomainInvariantException("Cannot update a deleted library.");
        
        if (PublicationCode == PublicationCode.ToPublished && model.PublicationCode == PublicationCode.ToDraft)
            throw new DomainInvariantException("Cannot draft a published library.");
        
        Name = model.Name;
        PrivacyCode = model.PrivacyCode;
        PublicationCode = model.PublicationCode;
        
        return this;
    }

    public void ChangeActivityCode(LibraryActivityCode activityCode)
    {
        ActivityCode = activityCode;
    }

    public void AddFolder(FolderBuildModel model)
    {
        if (_folders.Any(folder => folder.Name == model.Name))
            throw new DomainInvariantException("A folder with the same name already exists.");
        
        var folder = Folder.Create(model);
        _folders.Add(folder);
    }

    public void UpdateFolder(FolderId folderId, FolderBuildModel model)
    {
        if (_folders.Any(folder => folder.Name == model.Name && folder.Id != folderId))
            throw new DomainInvariantException("A folder with the same name already exists.");
        
        var folderToUpdate = _folders
            .Single(folder => folder.Id == folderId);
        
        

        folderToUpdate.Update(model);
    }

    public void RemoveFolder(FolderId folderId)
    {
        var folderToRemove = _folders.Single(folder => folder.Id == folderId);
        _folders.Remove(folderToRemove);
    }
}