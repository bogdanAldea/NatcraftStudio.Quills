using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;
using NatcraftStudio.Catalog.Integration;
using NatcraftStudio.Core.Api.Registrars;
using NatcraftStudio.Game.Endpoints.__Common;
using NatcraftStudio.Game.Integration;
using NatcraftStudio.System.Integration;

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
    .AddSystemDomain(builder.Configuration)
    .AddGameDomain(builder.Configuration)
    .AddCatalogDomain(builder.Configuration);

builder.Services.AddSignalR();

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

var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "uploads");

app.UseStaticFiles(); // for normal wwwroot

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",               // maps /uploads/* to wwwroot/uploads/*
    ServeUnknownFileTypes = false,          // keep this false for safety
    OnPrepareResponse = ctx =>
    {
        // Optional: cache 7 days
        ctx.Context.Response.Headers.CacheControl = "public,max-age=604800,immutable";
    }
});

app.UseRouting();

app.MapHub<NotificationsHub>("/hubs/notifications");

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