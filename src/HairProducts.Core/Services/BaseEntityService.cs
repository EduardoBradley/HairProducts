using Codexcite.Common;
using Codexcite.Common.Model;
using HairProducts.Core.Entities;
using HairProducts.Core.Interfaces;

namespace HairProducts.Core.Services;

/// <summary>
/// Clase base para las operaciones basicas de una Entidad
/// </summary>
/// <typeparam name="T">Entidad generica</typeparam>
/// <remarks>Constructor default</remarks>
/// <param name="repo">Repositorio generico de la entidad</param>
public class BaseEntityService<T>(IAsyncRepository<T> repo) : BaseLogged , IBaseEntityService<T> where T : BaseEntity
{
  /// <inheritdoc/>
  public async Task<Result<T>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
  {
    async Task<Result<T>> Operation()
    {
      var entity = await repo.GetByIdAsync(id, cancellationToken);

      if (entity == null)
        return new NotFound(resourceId: id.ToString(), 
          resourceType: typeof(T).ToString(), 
          message: $"No se encontro el registro con el Id: {id}");

      return entity;
    }


    return await this.ExecuteAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<T>> GetAsync(ISpecification<T> spec, CancellationToken cancellationToken)
  {
    async Task<Result<T>> Operation()
    {
      var entity = await repo.GetAsync(spec, cancellationToken);
      if (entity == null)
        return new NotFound(message: "No se ha encontrado ningún registro con esa especificación");
      return entity;
    }
    
    return await this.ExecuteAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<IReadOnlyList<T>>> GetAllAsync(CancellationToken cancellationToken)
  {
    async Task<IReadOnlyList<T>> Operation()
    {
      return await repo.ListAllAsync(cancellationToken);
    }
    
    return await this.ExecuteResultAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<IReadOnlyList<T>>> GetAllAsync(ISpecification<T> spec, CancellationToken cancellationToken)
  {
    async Task<IReadOnlyList<T>> Operation()
    {
      return await repo.ListAsync(spec, cancellationToken);
    }
    return await this.ExecuteResultAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<T>> AddAsync(T entity, CancellationToken cancellationToken)
  {
    async Task<T> Operation()
    {
      entity.CreatedAtUtc = DateTime.UtcNow;
      entity.ModifiedAtUtc = DateTime.UtcNow;
      return await repo.AddAsync(entity, cancellationToken);
    }
    
    return await this.ExecuteResultAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<T>> UpdateAsync(T entity, CancellationToken cancellationToken)
  {
    async Task<T> Operation()
    {
      entity.ModifiedAtUtc = DateTime.UtcNow;
      await repo.UpdateAsync(entity, cancellationToken);
      return entity;
    }

    return await this.ExecuteResultAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<T>> DeleteAsync(T entity, CancellationToken cancellationToken)
  {
    async Task<Result<T>> Operation()
    {
      await repo.DeleteAsync(entity, cancellationToken);
      return entity;
    }

    return await this.ExecuteAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }
  
  /// <inheritdoc/>
  public async Task<Result<Guid>> DeleteAsync(Guid id, CancellationToken cancellationToken)
  {
    async Task<Result<Guid>> Operation()
    {
      var entity = await repo.GetByIdAsync(id, cancellationToken);
      if (entity == null)
        return new NotFound(resourceId: id.ToString(), resourceType: typeof(T).ToString());
      await repo.DeleteAsync(entity, cancellationToken);
      return id;
    }

    return await this.ExecuteAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<int>> CountAsync(CancellationToken cancellationToken)
  {
    async Task<int> Operation()
    {
      var count = await repo.CountAsync(cancellationToken);
      return count;
    }
    
    return await this.ExecuteResultAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<int>> CountAsync(ISpecification<T> spec, CancellationToken cancellationToken)
  {
    async Task<int> Operation()
    {
      return await repo.CountAsync(spec, cancellationToken);
    }
    
    return await this.ExecuteResultAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<(IReadOnlyList<T>, int)>> GetAllPaginationAsync(
    ISpecification<T> spec,
    CancellationToken cancellationToken = default)
  {
    async Task<(IReadOnlyList<T>, int)> Operation()
    {
      var result = await repo.ListAsync(spec, cancellationToken);

      spec.IsPagingEnabled = false; // Asegurarse de que la paginación no afecte al recuento total

      var total = await repo.CountAsync(spec, cancellationToken);
      return (result, total);
    }

    return await this.ExecuteResultAsync(Operation, ExecuteSettings.Default(), cancellationToken: cancellationToken);
  }
}