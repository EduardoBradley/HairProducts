using HairProducts.Core.Entities;
using HairProducts.Core.Interfaces;

namespace HairProducts.Core.Services;

internal class RepositoryFactory(IServiceProvider serviceProvider) : IRepositoryFactory
{
  private readonly IServiceProvider _serviceProvider = serviceProvider;

  public IAsyncRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
  {
    var repository = _serviceProvider.GetService(typeof(IAsyncRepository<TEntity>));
    return repository is null
      ? throw new InvalidOperationException($"No se pudo resolver IAsyncRepository<{typeof(TEntity).Name}>.")
      : (IAsyncRepository<TEntity>)repository;
  }
}
