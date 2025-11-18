using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;

namespace NatcraftStudio.Catalog.Domain.Libraries.BuildModels;

public record FolderPermissionBuildModel
{
    public required MemberId MemberId { get; init; }
    public required LibraryPermissionCode PermissionCode { get; init; }
}