using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;

namespace NatcraftStudio.Catalog.Domain.Libraries.Entities;

public record LibraryPermission
{
    public required LibraryId LibraryId { get; init; }
    public required MemberId MemberId { get; init; }
    public required LibraryPermissionCode PermissionCode { get; init; }
}