using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.Enums;

namespace NatcraftStudio.Library.Domain.Entities;

public record FolderPermission
{
    public required FolderId Folder { get; init; }
    public required MemberId MemberId { get; init; }
    public required FolderPermissionCode PermissionCode { get; init; }
}