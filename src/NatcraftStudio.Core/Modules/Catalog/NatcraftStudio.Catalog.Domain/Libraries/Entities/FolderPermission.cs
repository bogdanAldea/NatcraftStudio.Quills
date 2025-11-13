using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;

namespace NatcraftStudio.Catalog.Domain.Libraries.Entities;

public record FolderPermission
{
    public required FolderId FolderId { get; init; }
    public required MemberId MemberId { get; init; }
    public required FolderPermissionCode PermissionCode { get; init; }
}