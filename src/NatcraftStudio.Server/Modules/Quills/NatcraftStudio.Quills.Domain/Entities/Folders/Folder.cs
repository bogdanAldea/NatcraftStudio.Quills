using NatcraftStudio.Quills.Domain.BuildModel.Folders;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Entities.FolderItems;
using NatcraftStudio.Quills.Domain.Enums.Folders;
using NatcraftStudio.Quills.Domain.Validators;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Folders;

public class Folder : IEntity<FolderId>
{
    private readonly List<FolderItem> _assets = new List<FolderItem>();
    private readonly List<FolderPermission> _permissions = new List<FolderPermission>();

    public static readonly EnumVerbose<FolderPermissionCode>[] PermissionCodes =
    [
        new EnumVerbose<FolderPermissionCode> { Name = "Can Read", Value = FolderPermissionCode.CanRead },
        new EnumVerbose<FolderPermissionCode> { Name = "Can Write", Value = FolderPermissionCode.CanWrite },
        new EnumVerbose<FolderPermissionCode> { Name = "Can Delete", Value = FolderPermissionCode.CanDelete },
    ];
    
    public FolderId Id { get; init; }

    public CampaignId CampaignId { get; private init; }

    public string Name { get; private set; } = null!;

    public IReadOnlyCollection<FolderItem> Assets => _assets;

    public IReadOnlyCollection<FolderPermission> Permissions => _permissions;

    public static async Task<Folder> CreateFolder(IFolderBuildModel model, CancellationToken cancellationToken)
    {
        var folder = new Folder
        {
            Id = new FolderId(Guid.NewGuid()),
            CampaignId = model.CampaignId,
            Name = model.Name,
        };
        
        await new FolderValidator()
            .ValidateDomainModelAsync(folder, cancellationToken);
        
        return folder;
    }

    public async Task<Folder> UpdateFolderName(string name, CancellationToken cancellationToken)
    {
        Name = name;
        
        await new FolderValidator()
            .ValidateDomainModelAsync(this, cancellationToken); 
        
        return this;
    }

    public async Task<Folder> AddAsset(FolderItem folderItem, CancellationToken cancellationToken)
    {
        var validator = new FolderValidator()
            .ValidateUniqueAssets(folderItem);
        
        _assets.Add(folderItem);

        await validator
            .ValidateDomainModelAsync(this, cancellationToken);

        return this;
    }

    public async Task<Folder> AddPermissions(IReadOnlyCollection<FolderPermission> permissions,
        CancellationToken cancellationToken)
    {
        _permissions.Clear();
        _permissions.AddRange(permissions);

        return await Task.Run(() => this, cancellationToken);
    }
}