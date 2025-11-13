using NatcraftStudio.Catalog.Domain.__Common;

namespace NatcraftStudio.Catalog.Domain.Libraries.BuildModels;

public record FolderBuildModel
{
    public LibraryId LibraryId { get; init; }
    public string Name { get; init; } = null!;

    public IReadOnlyCollection<FolderPermissionBuildModel> Permissions { get; init; } = new List<FolderPermissionBuildModel>();
}