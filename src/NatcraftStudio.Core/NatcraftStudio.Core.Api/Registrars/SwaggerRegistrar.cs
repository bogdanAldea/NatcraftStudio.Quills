using FastEndpoints.Swagger;

namespace NatcraftStudio.Core.Api.Registrars;

public static class SwaggerConfiguration
{
    public static WebApplicationBuilder ConfigureSwagger(this WebApplicationBuilder builder)
    {
        builder.Services
            .SwaggerDocument(SetCampaignDocument)
            .SwaggerDocument(SetInviteDocument)
            .SwaggerDocument(SetLibraryDocument)
            .SwaggerDocument(SetMapDocument)
            .SwaggerDocument(SetPlayerDocument)
            .SwaggerDocument(SetStoryDocument);
        
        return builder;
    }

    private static void SetInviteDocument(DocumentOptions options)
    {
        options.ShortSchemaNames = true;
        
        options.DocumentSettings = s =>
        {
            s.DocumentName = "Invites Api";
            s.Title = "Invites API";
            s.Version = "v1";
        };
        
        options.EndpointFilter = ep => ep.EndpointTags?.Contains("Invites") == true;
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
        
        options.EndpointFilter = ep => ep.EndpointTags?.Contains("Campaigns") == true;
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
}