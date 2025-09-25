using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Enums.FolderAsset;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Folders;

public class FolderAsset : IEntity<AssetId>
{
    public readonly EnumVerbose<FolderAssetPermissionCode>[] Permissions =
    [
        new EnumVerbose<FolderAssetPermissionCode>() { Name = "Can Read", Value = FolderAssetPermissionCode.CanRead }
    ];
    
    public AssetId Id { get; init; }

    public string Name { get; private set; } = null!;
}