using HairProducts.Core.Handlers;
using HairProducts.Core.Handlers.Utils;
using HairProducts.Core.Interfaces;
using HairProducts.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HairProducts.Core
{
  public static class CoreDI
  {
    public static IServiceCollection AddCoreToProject(this IServiceCollection services, IConfiguration configuration)
    {

      // services.AddArrangeOptions();

      //Services
      services.AddScoped(typeof(IBaseEntityService<>), typeof(BaseEntityService<>));
      // services.AddScoped<ICatalogService, CatalogService>();
      // services.AddScoped<IRepositoryFactory, RepositoryFactory>();
      //
      //Handlers
      services.AddGetBinaryFromBlobStorage();
      // services.AddGetAudits()
      //   .AddGetAuditDetails()
      //   .AddAddUnitMeasure()
      //   .AddUpdateUnitMeasure();

      return services;
    }
  }
}
