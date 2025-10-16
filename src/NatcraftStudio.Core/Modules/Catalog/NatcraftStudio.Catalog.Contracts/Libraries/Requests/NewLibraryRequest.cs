namespace NatcraftStudio.Catalog.Contracts.Libraries.Requests;

public record NewLibraryRequest
{
    public string Name { get; init; } = "Untitled Library";
    public Guid CampaignId { get; init; }

    public int PublicationCode { get; init; }

    public int PrivacyCode { get; init; }
}