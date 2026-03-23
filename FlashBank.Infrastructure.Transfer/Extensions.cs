using Confluent.Kafka;
using FlashBank.Application.Transfer.DTO;
using FlashBank.Application.Transfer.Interfaces;
using FlashBank.Domain.Interfaces.Transfer.Repository;
using FlashBank.Infrastructure.ServicesBuild;
using FlashBank.Infrastructure.Transfer.Context;
using FlashBank.Infrastructure.Transfer.Kafka.Messaging;
using FlashBank.Infrastructure.Transfer.Messaging;
using FlashBank.Infrastructure.Transfer.Repository;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FlashBank.Infrastructure.Transfer
{
    public static class Extensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<ContextDatabase>(options => options.UseNpgsql(configuration["DB_CONNECTION_STRING"]));
            ConexionUrl.Initialize(configuration);
            services.AddScoped<IContextDatabase, ContextDatabase>();
            services.AddScoped<ITransferRepository, TransferRepository>();
            //services.AddScoped<BasicAuthFilter>();

            services.Configure<OpcionesKafka>(configuration.GetSection(OpcionesKafka.NombreSeccion));

            var opcionesKafka = configuration.GetSection(OpcionesKafka.NombreSeccion).Get<OpcionesKafka>() ?? new OpcionesKafka();

            
            services.AddScoped<IKafkaPublisher, KafkaPublisher>();

            services.AddMassTransit(configurator =>
            {
                configurator.SetKebabCaseEndpointNameFormatter();

                configurator.UsingInMemory((_, _) =>
                {
                });

                configurator.AddRider(rider =>
                {
                    rider.AddProducer<TransactionRecordDTO>(opcionesKafka.TopicoTransactionInicio);

                    rider.UsingKafka((context, kafka) =>
                    {
                        kafka.Host(opcionesKafka.ServidoresBootstrap, host =>
                        {
                            if (!string.IsNullOrWhiteSpace(opcionesKafka.UsuarioSasl))
                            {
                                host.UseSasl(sasl =>
                                {
                                    sasl.Username = opcionesKafka.UsuarioSasl;
                                    sasl.Password = opcionesKafka.ContrasenasSasl;
                                    sasl.Mechanism = SaslMechanism.Plain;
                                    sasl.SecurityProtocol = SecurityProtocol.SaslSsl;
                                });
                            }
                        });
                    });
                });
            });


            return services;
        }

    }
}
