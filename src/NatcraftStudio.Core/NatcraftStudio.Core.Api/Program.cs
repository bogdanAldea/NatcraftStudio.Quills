using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Http.Features;
using NatcraftStudio.Catalog.Integration;
using NatcraftStudio.Core.Api.Registrars;
using NatcraftStudio.Game.Integration;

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
    .AddGameDomain(builder.Configuration)
    .AddCatalogDomain(builder.Configuration);

builder.Services.Configure<FormOptions>(config =>
{
    config.MultipartBodyLengthLimit = 256L * 1024 * 1024;
});

builder.WebHost.ConfigureKestrel(o =>
{
    o.Limits.MaxRequestBodySize = 256L * 1024 * 1024;
});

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