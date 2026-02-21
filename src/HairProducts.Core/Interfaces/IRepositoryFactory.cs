using HairProducts.Core.Entities;

namespace HairProducts.Core.Interfaces;

public interface IRepositoryFactory
{
  IAsyncRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity;
}
