using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace NatcraftStudio.Campaign.Endpoints.Invites.Groups;

public sealed class InviteGroup : Group
{
    public InviteGroup()
    {
        Configure("/invites/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Invites");
        });
    }
}