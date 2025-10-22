using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Domain.Libraries.Entities;

public class Folder : IEntity<FolderId>
{
    private readonly List<FolderItem> _folderItems = new();
    private readonly List<FolderPermission> _folderPermissions = new();
    
    public static readonly EnumVerbose<FolderPermissionCode>[] PermissionCodes =
    [
        new EnumVerbose<FolderPermissionCode> { Name = "Can Read", Value = FolderPermissionCode.CanRead },
        new EnumVerbose<FolderPermissionCode> { Name = "Can Write", Value = FolderPermissionCode.CanWrite },
        new EnumVerbose<FolderPermissionCode> { Name = "Can Delete", Value = FolderPermissionCode.CanDelete },
    ];
    
    public FolderId Id { get; init; }

    public LibraryId LibraryId { get; private set; }

    public string Name { get; private set; }

    public IReadOnlyCollection<FolderItem> FolderItems => _folderItems;

    public IReadOnlyCollection<FolderPermission> FolderPermissions => _folderPermissions;

    internal static Folder Create(FolderBuildModel model)
    {
        var folder = new Folder
        {
            Id = new FolderId(Guid.NewGuid()),
            LibraryId = model.LibraryId,
            Name = model.Name,
        };

        var permissions = model.Permissions
            .Select(permission => new FolderPermission
            {
                FolderId = folder.Id,
                MemberId = permission.MemberId,
                PermissionCode = permission.PermissionCode,
            })
            .ToList();
        
        folder._folderPermissions.AddRange(permissions);
        
        return folder;
    }

    internal Folder Update(FolderBuildModel model)
    {
        Name = model.Name;
        
        var permissions = model.Permissions
            .Select(permission => new FolderPermission
            {
                FolderId = Id,
                MemberId = permission.MemberId,
                PermissionCode = permission.PermissionCode,
            })
            .ToList();
        
        _folderPermissions.Clear();
        _folderPermissions.AddRange(permissions);
        
        return this;
    }
}