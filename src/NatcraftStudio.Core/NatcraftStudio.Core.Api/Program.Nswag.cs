/*
using FastEndpoints;
using FastEndpoints.Swagger;
using NatcraftStudio.Campaign.Integration;

partial class Program
{
    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(web =>
            {
                web.ConfigureServices((ctx, services) =>
                {
                    services.AddControllers();
                    services.AddEndpointsApiExplorer();
                    services.AddHttpContextAccessor();
                    services.AddFastEndpoints(o =>
                    {
                        o.Assemblies = new[]
                        {
                            typeof(NatcraftStudio.Campaign.Endpoints.Invites.Endpoints.SendInviteEndpoint).Assembly,
                        };
                    });
                    
                    services
                        .SwaggerDocument(options =>
                        {
                            options.DocumentSettings = s =>
                            {
                                s.DocumentName = "StoryModule";
                                s.Title = "Stories API";
                                s.Version = "v1";
                            };
                        })
                        .SwaggerDocument(options =>
                        {
                            options.DocumentSettings = s =>
                            {
                                s.DocumentName = "CampaignModule";
                                s.Title = "Campaigns API";
                                s.Version = "v1";
                            };
                            
                            options.EndpointFilter = endpoint =>
                                endpoint.EndpointTags?.Contains("Campaigns") == true &&
                                endpoint.EndpointTags?.Contains("Ignored") != true;
                        })
                        .SwaggerDocument(options =>
                        {
                            options.DocumentSettings = s =>
                            {
                                s.DocumentName = "MapModule";
                                s.Title = "Maps API";
                                s.Version = "v1";
                            };
                        })
                        .SwaggerDocument(options =>
                        {
                            options.DocumentSettings = s =>
                            {
                                s.DocumentName = "LibraryModule";
                                s.Title = "Libraries API";
                                s.Version = "v1";
                            };
                        });
                });
                
                web.Configure((ctx, app) =>
                {
                    app.UseRouting();

                    app.UseAuthentication();
                    app.UseAuthorization();

                    app.UseFastEndpoints();     // maps FastEndpoints

                    app.UseSwaggerGen();        // exposes /swagger/{doc}/swagger.json
                    app.UseSwaggerUi();

                    // If you keep controllers:
                    
                });
            });
}
*/
