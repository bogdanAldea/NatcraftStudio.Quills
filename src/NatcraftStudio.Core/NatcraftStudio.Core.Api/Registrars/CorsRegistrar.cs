namespace NatcraftStudio.Core.Api.Registrars;

public static class CorsConfiguration
{
    public static WebApplicationBuilder ConfigureCors(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            var corsUrls = builder.Configuration
                .GetSection("CorsConfig:Cors")
                .GetChildren()
                .Select(config => config.Value)
                .ToArray();
            
            options.AddPolicy("CorsPolicy",
                corsPolicyBuilder => corsPolicyBuilder
                    .WithOrigins(corsUrls!)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials());
        });
        
        return builder;
    }
}