using FastEndpoints;

namespace NatcraftStudio.Game.Endpoints.Players.Groups;

public sealed class PlayerGroup : Group
{
    public PlayerGroup()
    {
        Configure("/players/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Players");
        });
    }
}