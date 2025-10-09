using FastEndpoints;
using FastEndpoints.Swagger;
using NatcraftStudio.Campaign.Integration;
using NatcraftStudio.Core.Api;
using NatcraftStudio.Core.Api.Registrars;

var builder = WebApplication
    .CreateBuilder(args)
    .ConfigureCaching()
    .ConfigureCors()
    .ConfigureInternalServices()
    .ConfigureExternalAuthenticators()
    .ConfigureApi()
    .ConfigureSwagger()
    .ConfigureMassTransit();

/*builder.Services
    .AddOpenApi();*/

/*builder.Services.AddFastEndpoints(o =>
{
    o.Assemblies = new[]
    {
        typeof(NatcraftStudio.Campaign.Endpoints.Invites.Endpoints.SendInviteEndpoint).Assembly,
    };
});*/

builder.Services
    .AddCampaignModule(builder.Configuration);

var app = builder.Build();

/*if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}*/

app.UseCors("CorsPolicy");

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.UseHttpsRedirection();

app.MapControllers();

app.UseFastEndpoints(options =>
{
    options.Endpoints.ShortNames = true;
});

app.UseSwaggerGen();

app.Run();