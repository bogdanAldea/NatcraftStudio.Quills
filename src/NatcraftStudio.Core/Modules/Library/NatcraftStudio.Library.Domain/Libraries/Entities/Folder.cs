using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.LibraryAggregate.Enums;

namespace NatcraftStudio.Library.Domain.LibraryAggregate.Entities;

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

    public IReadOnlyCollection<FolderItem> FolderItems => _folderItems;

    public IReadOnlyCollection<FolderPermission> FolderPermissions => _folderPermissions;
}