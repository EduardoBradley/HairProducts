using HairProducts.Core.Entities;
using HairProducts.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HairProducts.Infra.Data;

public abstract class EfRepository<T, Y>(Y dbContext) : IAsyncRepository<T>
  where T : BaseEntity
  where Y : DbContext
{
  private readonly Y _dbContext = dbContext;

  private readonly DbSet<T> _entities = dbContext.Set<T>();

  //
  // Summary:
  //     Inicializa el repositorio con un contexto de Base de Datos
  //
  // Parameters:
  //   dbContext:
  //     DBContext con el cual interactuara el Repostiorio

  //
  // Summary:
  //     Obtiene un elemento por su id
  //
  // Parameters:
  //   id:
  //     Id del elemento
  //
  // Returns:
  //     Entidad de tipo T
  public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
  {
    return await _entities.FindAsync([id], cancellationToken: cancellationToken);
  }

  //
  // Summary:
  //     Regresa un listado de todas las entidades
  //
  // Returns:
  //     Coleccion de entidades
  public async Task<IReadOnlyList<T>> ListAllAsync(CancellationToken cancellationToken = default)
  {
    return await _entities.AsNoTracking().ToListAsync(cancellationToken: cancellationToken);
  }

  //
  // Summary:
  //     Agrega una Entidad al repositorio
  //
  // Parameters:
  //   entity:
  //     Entidad de tipo T a agregar
  //
  // Returns:
  //     Entidad actualizada, con su Id generado
  public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
  {
    _entities.Add(entity);
    await _dbContext.SaveChangesAsync(cancellationToken);
    return entity;
  }

  //
  // Summary:
  //     Actualiza los valores de una entidad en el repositorio
  //
  // Parameters:
  //   entity:
  //     Entidad T a actualizar
  public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
  {
    _entities.Attach(entity);
    _dbContext.Entry(entity).State = EntityState.Modified;
    await _dbContext.SaveChangesAsync(cancellationToken);
  }

  //
  // Summary:
  //     Elimina una entidad del repositorio
  //
  // Parameters:
  //   id:
  //     Id de la entidad a eliminar
  public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
  {
    T? val = await _entities.FindAsync(new object?[] { id }, cancellationToken: cancellationToken);
    if (val != null)
    {
      _entities.Remove(val);
      await _dbContext.SaveChangesAsync(cancellationToken);
    }
  }

  //
  // Summary:
  //     Elimina una entidad del repositorio
  //
  // Parameters:
  //   entity:
  //     Entidad T a eliminar
  public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
  {
    _entities.Remove(entity);
    await _dbContext.SaveChangesAsync(cancellationToken);
  }

  //
  // Summary:
  //     Busca una entidad segun una especificacion
  //
  // Parameters:
  //   spec:
  //     Reglas definidas en la especificacion para encontrar un registro
  //
  // Returns:
  //     Entidad encontrada, o nulo
  public async Task<T?> GetAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
  {
    return await ApplySpecification(spec).FirstOrDefaultAsync(cancellationToken: cancellationToken);
  }

  //
  // Summary:
  //     Busca un conjunto de entidades, segun una especificacion
  //
  // Parameters:
  //   spec:
  //     Reglas definidas en la especificacion para encontrar multiples entidades del
  //     repositorio
  //
  // Returns:
  //     Coleccion de entidades o nulo si no hubo coincidencias
  public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
  {
    return await ApplySpecification(spec).AsNoTracking().ToListAsync(cancellationToken: cancellationToken);
  }

  private protected IQueryable<T> ApplySpecification(ISpecification<T> spec)
  {
    return SpecificationEvaluator<T>.GetQuery(_entities.AsQueryable(), spec);
  }

  //
  // Summary:
  //     Regresa la cantidad de elementos
  //
  // Returns:
  //     Numero de elementos
  public async Task<int> CountAsync(CancellationToken cancellationToken = default)
  {
    return await _entities.CountAsync(cancellationToken: cancellationToken);
  }

  //
  // Summary:
  //     Regresa la cantidad de elementos filtrado por alguna propiedad de la entidad
  //
  //
  // Returns:
  //     Numero de elementos
  public async Task<int> CountAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
  {
    return await ApplySpecification(spec).CountAsync(cancellationToken: cancellationToken);
  }
}
