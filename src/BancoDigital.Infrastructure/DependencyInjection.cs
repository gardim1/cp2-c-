using BancoDigital.Infrastructure.Data;
using BancoDigital.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Oracle.EntityFrameworkCore.Infrastructure.Internal;

namespace BancoDigital.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBancoInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Oracle");

        services.AddDbContext<BancoDbContext>(opts =>
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                opts.UseOracle(connectionString, o => o.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19));
            }
        });

        services.AddSingleton<InMemoryContratacaoQueue>();
        services.AddSingleton<IContratacaoPublisher, InMemoryContratacaoPublisher>();
        services.AddHostedService<ContratacaoBackgroundConsumer>();

        return services;
    }
}
