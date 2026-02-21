using Codexcite.Common.Model;
using HairProducts.Core.Entities;

namespace HairProducts.Core.Interfaces;

/// <summary>
/// Clase base para las operaciones basicas de una Entidad
/// </summary>
/// <typeparam name="T">Entidad generica</typeparam>
public interface IBaseEntityService<T> where T : BaseEntity
{
  /// <summary>Obtiene un elemento por su Id</summary>
  /// <param name="id">Id de la entidad</param>
  /// <param name="cancellationToken"></param>
  /// <returns>La entidad T</returns>
  Task<Result<T>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

  /// <summary>
  /// Obtiene un elemento buscando por alguno de sus campos y/o extendiendo sus propiedades
  /// </summary>
  /// <param name="spec">Especificacion de los filtros o expansiones de las propiedades</param>
  /// <param name="cancellationToken"></param>
  /// <returns>Entidad </returns>
  Task<Result<T>> GetAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

  /// <summary>Listado de todos los elementos</summary>
  /// <returns>Listado de elementos</returns>
  Task<Result<IReadOnlyList<T>>> GetAllAsync(CancellationToken cancellationToken = default);

  /// <summary>
  /// Listado de los elementos filtrados por alguna propiedad
  /// </summary>
  /// <param name="spec">Especificacion para filtrar o expandir propiedades</param>
  /// <param name="cancellationToken"></param>
  /// <returns>Listado de elementos</returns>
  Task<Result<IReadOnlyList<T>>> GetAllAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

  /// <summary>Agregar una nueva entidad</summary>
  /// <param name="entity">Entidad</param>
  /// <param name="cancellationToken"></param>
  /// <returns>Entidad agregada, con su Id generado</returns>
  Task<Result<T>> AddAsync(T entity, CancellationToken cancellationToken = default);

  /// <summary>Actualiza una entidad en el repositorio</summary>
  /// <param name="entity">Entidad Nueva</param>
  /// <param name="cancellationToken"></param>
  /// <returns></returns>
  Task<Result<T>> UpdateAsync(T entity, CancellationToken cancellationToken = default);

  /// <summary>Elimina una entidad del repositorio</summary>
  /// <param name="entity"></param>
  /// <param name="cancellationToken"></param>
  /// <returns></returns>
  Task<Result<T>> DeleteAsync(T entity, CancellationToken cancellationToken = default);

  /// <summary>Elimina una entidad del repositorio</summary>
  /// <param name="id">Id de la entidad a eliminar</param>
  /// <param name="cancellationToken"></param>
  /// <returns></returns>
  Task<Result<Guid>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

  /// <summary>Regresa la cantidad de elementos</summary>
  /// <returns>Numero de elementos</returns>
  Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

  /// <summary>
  /// Regresa la cantidad de elementos filtrado por alguna propiedad de la entidad
  /// </summary>
  /// <param name="spec">Especificacion con los filtros</param>
  /// <param name="cancellationToken"></param>
  /// <returns>Numero de elementos</returns>
  Task<Result<int>> CountAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

  /// <summary>
  /// Recupera una lista paginada de entidades y el recuento total de entidades que coinciden con los criterios especificados.
  /// </summary>
  /// <remarks>La lista devuelta representa las entidades que satisfacen la especificación dada, mientras que el total
  /// representa el número de entidades que cumplen los criterios, independientemente de la paginación.</remarks>
  /// <param name="spec">La especificación que define los criterios de filtrado y paginación.</param>
  /// <param name="cancellationToken"></param>
  /// <returns>Una tupla que contiene una lista de sólo lectura de entidades que coinciden con los criterios y el recuento total de entidades coincidentes.</returns>
  Task<Result<(IReadOnlyList<T>, int)>> GetAllPaginationAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

}