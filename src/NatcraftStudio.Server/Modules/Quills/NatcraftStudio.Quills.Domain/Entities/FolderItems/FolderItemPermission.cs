using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Enums.FolderItems;

namespace NatcraftStudio.Quills.Domain.Entities.FolderItems;

public record FolderItemPermission
{
    public FolderItemId FolderItemId { get; init; }
    public ParticipantId ParticipantId { get; init; }
    public FolderItemPermissionCode PermissionCode { get; init; }
}