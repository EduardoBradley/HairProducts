using HairProducts.Core.Entities;

namespace HairProducts.Infra.Data
{
  public class BaseRepository<T>(DataBaseContext dbContext) : EfRepository<T, DataBaseContext>(dbContext) where T : BaseEntity
  {
  }
}
