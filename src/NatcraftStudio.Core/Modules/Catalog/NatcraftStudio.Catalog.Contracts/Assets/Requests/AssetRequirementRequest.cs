namespace NatcraftStudio.Catalog.Contracts.Assets.Requests;

public record AssetRequirementRequest
{
    public Guid? AssetId { get; init; }
    public Guid CampaignId { get; init; }
}