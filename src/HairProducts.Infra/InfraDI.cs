using HairProducts.Core.Interfaces;
using HairProducts.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HairProducts.Infra;

public static class InfraDI
{
  public static IServiceCollection AddInfraToProject(this IServiceCollection services, IConfiguration configuration,
    string connectionStringName = "DefaultConnection")
  {
    // Register repositories and other infra services here
    // Example: services.AddScoped<IUnitMeasureRepository, UnitMeasureRepository>();
    // Add any other necessary infra dependencies

    services.AddDbContext<DataBaseContext>(options =>
    {
      options.UseSqlServer(configuration.GetConnectionString(connectionStringName));
    });

    //DI entidades basicas
    services.AddScoped(typeof(IAsyncRepository<>), typeof(BaseRepository<>));

    return services;
  }
}
