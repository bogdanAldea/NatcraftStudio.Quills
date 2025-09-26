using FastEndpoints.Swagger;

namespace NatcraftStudio.Core.Api.Registrars;

public static class SwaggerConfiguration
{
    public static WebApplicationBuilder ConfigureSwagger(this WebApplicationBuilder builder)
    {
        builder.Services
            .SwaggerDocument(SetCampaignDocument)
            .SwaggerDocument(SetLibraryDocument)
            .SwaggerDocument(SetMapDocument)
            .SwaggerDocument(SetPlayerDocument)
            .SwaggerDocument(SetStoryDocument);
        
        return builder;
    }

    private static void SetStoryDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "StoryModule";
            s.Title = "Stories API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = e => e.EndpointTags?.Contains("Story") is true;
    }

    private static void SetCampaignDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "CampaignModule";
            s.Title = "Campaigns API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = endpoint =>
            endpoint.EndpointTags?.Contains("Campaign") == true &&
            endpoint.EndpointTags?.Contains("Ignored") != true;
    }
    
    private static void SetMapDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "MapModule";
            s.Title = "Maps API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = endpoint =>
            endpoint.EndpointTags?.Contains("Map") == true &&
            endpoint.EndpointTags?.Contains("Ignored") != true;
    }
    
    private static void SetLibraryDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "LibraryModule";
            s.Title = "Libraries API";
            s.Version = "v1";
        };

        options.EndpointFilter = endpoint =>
            endpoint.EndpointTags?.Contains("Library") == true;
    }
    
    private static void SetPlayerDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "PlayerModule";
            s.Title = "Players API";
            s.Version = "v1";
        };

        options.EndpointFilter = endpoint =>
            endpoint.EndpointTags?.Contains("Player") == true;
    }
}