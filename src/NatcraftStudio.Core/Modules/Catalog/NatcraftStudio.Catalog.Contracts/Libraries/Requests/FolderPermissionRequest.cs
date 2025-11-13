namespace NatcraftStudio.Catalog.Contracts.Libraries.Requests;

public record FolderPermissionRequest
{
    public required Guid MemberId { get; init; }
    public required int PermissionCode { get; init; }
}