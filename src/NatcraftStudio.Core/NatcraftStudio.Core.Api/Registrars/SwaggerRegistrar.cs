using FastEndpoints.Swagger;

namespace NatcraftStudio.Core.Api.Registrars;

public static class SwaggerConfiguration
{
    public static WebApplicationBuilder ConfigureSwagger(this WebApplicationBuilder builder)
    {
        builder.Services
            .SwaggerDocument(SetAssetDocument)
            .SwaggerDocument(SetCampaignDocument)
            .SwaggerDocument(SetLibraryDocument)
            .SwaggerDocument(SetMapDocument)
            .SwaggerDocument(SetPlayerDocument)
            .SwaggerDocument(SetStoryDocument)
            .SwaggerDocument(SetAccountDocument);
        
        return builder;
    }
    
    private static void SetAssetDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Asset Api";
            s.Title = "Asset API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = ep =>
            ep.EndpointTags?.Contains("Assets") == true &&
            ep.EndpointTags?.Contains("Ignore") != true;
    }

    private static void SetStoryDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Story Api";
            s.Title = "Stories API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = ep => ep.EndpointTags?.Contains("Stories") == true;
    }

    private static void SetCampaignDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Campaigns Api";
            s.Title = "Campaigns API";
            s.Version = "v1";
        };

        options.EndpointFilter = ep =>
            ep.EndpointTags?.Contains("Campaigns") == true &&
            ep.EndpointTags?.Contains("Ignore") != true;
    }
    
    private static void SetMapDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Maps Api";
            s.Title = "Maps API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = ep => ep.EndpointTags?.Contains("Maps") == true;
    }
    
    private static void SetLibraryDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Libraries Api";
            s.Title = "Libraries API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = ep => ep.EndpointTags?.Contains("Libraries") == true;
    }
    
    private static void SetPlayerDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Players Api";
            s.Title = "Players API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = ep => ep.EndpointTags?.Contains("Players") == true;
    }
    
    private static void SetAccountDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Accounts Api";
            s.Title = "Accounts API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = ep => ep.EndpointTags?.Contains("Accounts") == true;
    }
}