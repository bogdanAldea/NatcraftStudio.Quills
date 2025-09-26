using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace NatcraftStudio.Core.Api.Registrars;

public static class AuthenticationRegistrar
{
    public static WebApplicationBuilder ConfigureExternalAuthenticators(this WebApplicationBuilder builder)
    {
        var authority = builder.Configuration["AuthenticationSettings:Auth0:Authority"];
        var audience = builder.Configuration["AuthenticationSettings:Auth0:Audience"];
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
        };
        
        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.TokenValidationParameters = tokenValidationParameters;
            });
        
        return builder;
    }
}