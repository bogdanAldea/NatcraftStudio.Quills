using MassTransit;
using NatcraftStudio.Core.Infrastructure.Consumers;

namespace NatcraftStudio.Core.Api.Registrars;

public static class MassTransitRegistration
{
    public static WebApplicationBuilder ConfigureMassTransit(this WebApplicationBuilder builder)
    {
        var transport = builder.Configuration["Messaging:Transport"];

        builder.Services.AddMassTransit(config =>
        {
            RegisterConsumers(config);
            
            switch (transport)
            {
                case "InMemory":
                    config.UseInMemory(builder);
                    break;
                case "RabbitMQ":
                    config.UseRabbitMq(builder);
                    break;
                
                default:
                    throw new NotSupportedException($"Transport '{transport}' not supported");
            }
        });
        
        return builder;
    }

    private static void RegisterConsumers(IBusRegistrationConfigurator configurator)
    {
        /*configurator.AddConsumer<PlayableCharacterCreatedConsumer>();*/
        configurator.AddConsumer<CampaignCreatedConsumer>();
    }

    private static void UseInMemory(this IBusRegistrationConfigurator configurator, WebApplicationBuilder builder)
    {
        configurator.UsingInMemory((context, cfg) => cfg.ConfigureEndpoints(context));
    }

    private static void UseRabbitMq(this IBusRegistrationConfigurator configurator, WebApplicationBuilder builder)
    {
        configurator.UsingRabbitMq((context, mqConfig) =>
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
    }
}