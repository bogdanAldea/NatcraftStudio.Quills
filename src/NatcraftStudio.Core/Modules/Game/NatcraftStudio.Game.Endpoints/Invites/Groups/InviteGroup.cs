using FastEndpoints;

namespace NatcraftStudio.Game.Endpoints.Invites.Groups;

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