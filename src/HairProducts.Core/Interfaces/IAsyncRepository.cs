using HairProducts.Core.Entities;

namespace HairProducts.Core.Interfaces;

/// <summary>
/// Interfaz base generica de los repositorios asincronos del proyecto
/// </summary>
/// <typeparam name="T">Tipo de dato de los Elementos que regresa la coleccion</typeparam>
public interface IAsyncRepository<T> where T : BaseEntity
{
  /// <summary>Obtiene un elemento por su llave primaria ID</summary>
  /// <param name="id">Id del elemento a obtener</param>
  /// <returns>Elemento</returns>
  Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

  /// <summary>Obtiene un elemento utilizando un ISpecification</summary>
  /// <param name="spec">Specitifaction de filtro</param>
  /// <returns>Elemento</returns>
  Task<T?> GetAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

  /// <summary>Listado de todos los elementos del repositorio</summary>
  /// <returns>Lista solo lectura de elementos</returns>
  Task<IReadOnlyList<T>> ListAllAsync(CancellationToken cancellationToken = default);

  /// <summary>
  /// Listado de los elementos del repositorio filtrados por una condicion
  /// </summary>
  /// <param name="spec">Especificacion para filtarar u ordenar los elementos</param>
  /// <returns>Lista solo lectura de elementos</returns>
  Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

  /// <summary>Agregar entidad al repositorio</summary>
  /// <param name="entity">Entidad</param>
  /// <returns></returns>
  Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

  /// <summary>Actualiza una entidad al repositorio</summary>
  /// <param name="entity">Entidad</param>
  /// <returns></returns>
  Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

  /// <summary>Elimina una entidad del repositorio</summary>
  /// <param name="entity">Entidad</param>
  /// <returns></returns>
  Task DeleteAsync(T entity, CancellationToken cancellationToken = default);

  /// <summary>Elimina una entidad del repositorio</summary>
  /// <param name="id">Id de la entidad a eliminar</param>
  /// <returns></returns>
  Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

  /// <summary>Regresa la cantidad de elementos</summary>
  /// <returns>Numero de elementos</returns>
  Task<int> CountAsync(CancellationToken cancellationToken = default);

  /// <summary>
  /// Regresa la cantidad de elementos filtrado por alguna propiedad de la entidad
  /// </summary>
  /// <returns>Numero de elementos</returns>
  Task<int> CountAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);
}
