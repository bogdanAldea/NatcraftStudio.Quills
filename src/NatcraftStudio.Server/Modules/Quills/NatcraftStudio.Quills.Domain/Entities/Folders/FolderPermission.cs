using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Enums.Folders;

namespace NatcraftStudio.Quills.Domain.Entities.Folders;

public record FolderPermission
{
    public required FolderId Folder { get; init; }
    public required ParticipantId ParticipantId { get; init; }
    public required FolderPermissionCode PermissionCode { get; init; }
}