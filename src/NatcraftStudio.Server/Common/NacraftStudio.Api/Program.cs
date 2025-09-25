using FastEndpoints;
using FastEndpoints.Swagger;
using NacraftStudio.Api.Registrars;
using NatcraftStudio.Identity.Integration.Registrars;
using NatcraftStudio.Infrastructure;
using NatcraftStudio.Quills.Integration.Registrars;

var builder = WebApplication
    .CreateBuilder(args)
    .ConfigureCaching()
    .ConfigureCors()
    .ConfigureExternalAuthenticators()
    .ConfigureApi()
    .ConfigureInternalServices()
    .ConfigureSwagger();
    
builder.Services
    .AddInfraInternalServices()
    .AddQuillsModuleRegistration(builder.Configuration)
    .RegisterIdentityModuleRegistration(builder.Configuration);

builder.Services.AddFastEndpoints();
    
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

/*app.UseSwaggerUi(s =>
{
    s.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute("Accounts", "/swagger/Accounts/swagger.json"));
    s.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute("Campaigns", "/swagger/Campaigns/swagger.json"));
    s.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute("Assets", "/swagger/Assets/swagger.json"));
});*/
    
app.Run();