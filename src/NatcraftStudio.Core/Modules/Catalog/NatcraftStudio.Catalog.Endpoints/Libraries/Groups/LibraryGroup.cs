using FastEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

public sealed class LibraryGroup : Group
{
    public LibraryGroup()
    {
        Configure("/libraries/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Libraries");
        });
    }
}