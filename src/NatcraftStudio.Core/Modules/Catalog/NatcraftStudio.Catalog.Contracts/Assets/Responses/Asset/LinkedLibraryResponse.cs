namespace NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;

public record LinkedLibraryResponse
{
    public required Guid LibraryId { get; init; }
    public required string Name { get; init; }
}