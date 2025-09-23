namespace NatcraftStudio.Identity.Contracts.Responses;

public record PlayerResponse
{
    public Guid Id { get; init; }
    
    public Guid CampaignId { get; set; }
    
    public Guid AccountId { get; set; }
    
}