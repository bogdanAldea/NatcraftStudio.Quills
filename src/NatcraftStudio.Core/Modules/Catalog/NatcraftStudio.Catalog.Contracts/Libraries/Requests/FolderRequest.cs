namespace NatcraftStudio.Catalog.Contracts.Libraries.Requests;

public record FolderRequest
{
    public required string Name { get; init; }
    public required IReadOnlyCollection<FolderPermissionRequest> Permissions { get; init; }
}

public record FolderPermissionRequest
{
    public required Guid MemberId { get; init; }
    public required int PermissionCode { get; init; }
}