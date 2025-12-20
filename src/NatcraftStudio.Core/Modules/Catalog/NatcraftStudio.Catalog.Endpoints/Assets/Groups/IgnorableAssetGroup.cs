using FastEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Assets.Groups;

public sealed class IgnorableAssetGroup : Group
{
    public IgnorableAssetGroup()
    {
        Configure("/assets/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Assets", "Ignore");
        });
    }
}