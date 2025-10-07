using FastEndpoints;
using FastEndpoints.Swagger;
using NatcraftStudio.Core.Api;
using NatcraftStudio.Core.Api.Registrars;

var builder = WebApplication
    .CreateBuilder(args)
    .ConfigureCaching()
    .ConfigureCors()
    .ConfigureInternalServices()
    .ConfigureExternalAuthenticators()
    .ConfigureApi()
    .ConfigureMassTransit()
    .ConfigureSwagger();

builder.Services
    .AddOpenApi();

builder.Services
    .AddFastEndpoints();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseCors("CorsPolicy");

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.UseHttpsRedirection();

app.MapControllers();

app.UseFastEndpoints(options =>
    {
        options.Endpoints.ShortNames = true;
    })
    .UseSwaggerGen();

app.Run();