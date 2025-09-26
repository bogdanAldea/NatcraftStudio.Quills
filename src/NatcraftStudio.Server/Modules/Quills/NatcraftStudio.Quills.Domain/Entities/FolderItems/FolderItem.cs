using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Enums.FolderItems;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.FolderItems;

public class FolderItem : IEntity<FolderItemId>
{
    public readonly EnumVerbose<FolderItemPermissionCode>[] Permissions =
    [
        new() { Name = "Can Read", Value = FolderItemPermissionCode.CanRead }
    ];
    
    public FolderItemId Id { get; init; }

    public string Name { get; private set; } = null!;

}