using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Requests;

public record LibraryRequest
{
    public required string Name { get; init; }
    public required Guid CampaignId { get; init; }
    public required string CreatedByUser { get; init; }
    public int PublicationCode { get; init; }
    public int PrivacyCode { get; init; }
    public required IReadOnlyCollection<AllowedAssetRequest> AllowedAssets { get; init; }
}

public record AllowedAssetRequest
{
    public required IntVerbose AssetCode { get; init; }
}