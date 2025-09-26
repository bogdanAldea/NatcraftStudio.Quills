using MassTransit;

namespace NatcraftStudio.Core.Api.Registrars;

public static class MassTransitRegistration
{
    public static WebApplicationBuilder ConfigureMassTransit(this WebApplicationBuilder builder)
    {
        var transport = builder.Configuration["Messaging:Transport"];

        builder.Services.AddMassTransit(config =>
        {
            switch (transport)
            {
                case "InMemory":
                    config.UsingInMemory((context, cfg) => cfg.ConfigureEndpoints(context));
                    break;
                case "RabbitMQ":
                    config.UsingRabbitMq((context, mqConfig) =>
                    {
                        var host = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
                        var vhost = builder.Configuration["RabbitMQ:VirtualHost"] ?? "/";
                        var user = builder.Configuration["RabbitMQ:Username"] ?? "guest";
                        var pass = builder.Configuration["RabbitMQ:Password"] ?? "guest";

                        mqConfig.Host(host, vhost, h =>
                        {
                            h.Username(user);
                            h.Password(pass);
                        });

                        mqConfig.ConfigureEndpoints(context);
                    });
                    break;
                
                default:
                    throw new NotSupportedException($"Transport '{transport}' not supported");
            }
        });
        
        return builder;
    }
}