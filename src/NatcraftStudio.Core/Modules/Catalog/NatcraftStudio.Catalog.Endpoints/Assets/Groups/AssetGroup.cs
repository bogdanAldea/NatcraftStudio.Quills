using FastEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Assets.Groups;

public sealed class AssetGroup : Group
{
    public AssetGroup()
    {
        Configure("/assets/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Assets");
        });
    }
}