using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        var provider = configuration["DatabaseProvider"]
            ?? throw new InvalidOperationException("'DatabaseProvider' is not configured.");

        services.AddDbContext<AppDbContext>(options =>
        {
            _ = provider switch
            {
                "SqlServer"  => options.UseSqlServer(connectionString,
                                    sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)),
                "PostgreSQL" => options.UseNpgsql(connectionString,
                                    npg => npg.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)),
                _ => throw new InvalidOperationException($"Unsupported database provider: '{provider}'. Supported values: SqlServer, PostgreSQL.")
            };
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
