using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Enums.FolderAsset;

namespace NatcraftStudio.Quills.Domain.Entities.Folders;

public record AssetPermission
{
    public AssetId AssetId { get; init; }
    public PlayerId PlayerId { get; init; }
    public FolderAssetPermissionCode PermissionCode { get; init; }
}