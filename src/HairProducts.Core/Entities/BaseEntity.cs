namespace HairProducts.Core.Entities;

/// <summary>Clase base para entidades de EF</summary>
public abstract class BaseEntity
{
  /// <summary>Id de la entidad, PK</summary>
  public Guid Id { get; set; }

  /// <summary>Fecha creacion de la entidad</summary>
  public DateTime CreatedAtUtc { get; set; }

  /// <summary>Ultima modificacion de la entidad</summary>
  public DateTime ModifiedAtUtc { get; set; }

  public BaseEntity()
  {
    this.CreatedAtUtc = DateTime.UtcNow;
    this.ModifiedAtUtc = DateTime.UtcNow;
  }

}
