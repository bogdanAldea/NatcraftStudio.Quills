using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.Libraries.Enums;

namespace NatcraftStudio.Library.Domain.Libraries.Entities;

public record FolderPermission
{
    public required FolderId Folder { get; init; }
    public required MemberId MemberId { get; init; }
    public required FolderPermissionCode PermissionCode { get; init; }
}