using FastEndpoints;
using FastEndpoints.Swagger;
using NatcraftStudio.Campaign.Integration;
using NatcraftStudio.Core.Api.Registrars;
using NatcraftStudio.Library.Integration;

var builder = WebApplication
    .CreateBuilder(args)
    .ConfigureCaching()
    .ConfigureCors()
    .ConfigureInternalServices()
    .ConfigureExternalAuthenticators()
    .ConfigureApi()
    .ConfigureSwagger()
    .ConfigureMassTransit();

builder.Services
    .AddCampaignModule(builder.Configuration)
    .AddLibraryModule(builder.Configuration);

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