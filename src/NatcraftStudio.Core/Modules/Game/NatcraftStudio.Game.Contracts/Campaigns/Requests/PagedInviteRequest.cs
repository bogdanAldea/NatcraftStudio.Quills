using FastEndpoints;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record PagedInviteRequest
{
    [QueryParam]
    public int PageSize { get; set; } = 6;

    [QueryParam]
    public int CurrentPage { get; set; } = 1;
}