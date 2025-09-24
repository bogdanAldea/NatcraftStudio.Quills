using FastEndpoints.Swagger;

namespace NacraftStudio.Api.Registrars;

public static class SwaggerConfiguration
{
    public static WebApplicationBuilder ConfigureSwagger(this WebApplicationBuilder builder)
    {
        builder.Services
            .SwaggerDocument(SetIdentityDocument)
            .SwaggerDocument(SetQuillsDocument);
        
        return builder;
    }

    private static void SetIdentityDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Identity";
            s.Title = "Identity API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = e => e.EndpointTags?.Contains("Identity") is true;
    }

    private static void SetQuillsDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Quills";
            s.Title = "Quills API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = endpoint =>
            endpoint.EndpointTags?.Contains("Quills") == true &&
            endpoint.EndpointTags?.Contains("Ignored") != true;
    }
}