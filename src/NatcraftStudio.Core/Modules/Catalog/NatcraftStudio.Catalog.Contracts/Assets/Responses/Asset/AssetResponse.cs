using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;

public record AssetResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Tags { get; init; }
    public required string PictureUrl { get; set; }
    public required IntVerbose Publication { get; init; }
    public required Guid Library { get; init; }
    public required Guid Definition { get; init; }
    public required Guid Template { get; init; }
}