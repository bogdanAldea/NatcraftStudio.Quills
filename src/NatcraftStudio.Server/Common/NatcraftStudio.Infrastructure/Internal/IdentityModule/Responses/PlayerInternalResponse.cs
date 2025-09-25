namespace NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;

public record PlayerInternalResponse
{
    public Guid Id { get; init; }
    
    public Guid CampaignId { get; set; }
    
    public Guid AccountId { get; set; }
    
}