using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Oracle.EntityFrameworkCore.Infrastructure.Internal;

namespace BancoDigital.Infrastructure.Data;

public class BancoDbContextFactory : IDesignTimeDbContextFactory<BancoDbContext>
{
    public BancoDbContext CreateDbContext(string[] args)
    {
        var apiPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "BancoDigital.Api"));
        if (!File.Exists(Path.Combine(apiPath, "appsettings.json")))
            apiPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "src", "BancoDigital.Api"));

        var config = new ConfigurationBuilder()
            .SetBasePath(apiPath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("Oracle")
            ?? throw new InvalidOperationException("ConnectionStrings:Oracle não configurada.");

        var options = new DbContextOptionsBuilder<BancoDbContext>()
            .UseOracle(connectionString, o => o.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19))
            .Options;

        return new BancoDbContext(options);
    }
}
