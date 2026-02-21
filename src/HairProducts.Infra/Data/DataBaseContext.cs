using HairProducts.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HairProducts.Infra.Data;

public class DataBaseContext(DbContextOptions<DataBaseContext> options) : IdentityDbContext<ApplicationUser>(options)
{
  // public virtual DbSet<Provider> Providers { get; set; }
  // public virtual DbSet<RawMaterial> RawMaterials { get; set; }
  // public virtual DbSet<RawMaterialHistory> RawMaterialHistories { get; set; }
  // public virtual DbSet<RawMaterialInventory> RawMaterialInventories { get; set; }
  // public virtual DbSet<RawMaterialProvider> RawMaterialProviders { get; set; }
  // public virtual DbSet<RawMaterialType> RawMaterialTypes { get; set; }
  // public virtual DbSet<UnitMeasure> UnitMeasures { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // ⚠️ Llamar SIEMPRE a la base para aplicar configuración de Identity
    base.OnModelCreating(modelBuilder);

    modelBuilder.UseCollation("Latin1_General_100_CI_AI_SC_UTF8");

    // modelBuilder.Entity<Provider>(entity =>
    // {
    //   entity.ToTable("Provider");
    //
    //   entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
    //   entity.Property(e => e.Active).HasDefaultValue(false);
    //   entity.Property(e => e.Email).HasMaxLength(100);
    //   entity.Property(e => e.PhoneNumber)
    //       .HasMaxLength(10)
    //       .IsUnicode(false);
    // });
    //
    // modelBuilder.Entity<RawMaterial>(entity =>
    // {
    //   entity.ToTable("RawMaterial");
    //
    //   entity.HasIndex(e => e.RawMaterialTypeId, "IX_RawMaterial_RawMaterialTypeId");
    //
    //   entity.HasIndex(e => e.UnitId, "IX_RawMaterial_UnitId");
    //
    //   entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
    //
    //   entity.HasOne(d => d.RawMaterialType).WithMany(p => p.RawMaterials)
    //       .HasForeignKey(d => d.RawMaterialTypeId)
    //       .HasConstraintName("FK_RawMaterial_RawMaterialType");
    //
    //   entity.HasOne(d => d.Unit).WithMany(p => p.RawMaterials)
    //       .HasForeignKey(d => d.UnitId)
    //       .HasConstraintName("FK_RawMaterial_UnitMeasure");
    // });
    //
    // modelBuilder.Entity<RawMaterialHistory>(entity =>
    // {
    //   entity.ToTable("RawMaterialHistory");
    //
    //   entity.HasIndex(e => e.RawMaterialId, "IX_RawMaterialHistory_RawMaterialId");
    //
    //   entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
    //
    //   entity.HasOne(d => d.RawMaterial).WithMany(p => p.RawMaterialHistories)
    //       .HasForeignKey(d => d.RawMaterialId)
    //       .OnDelete(DeleteBehavior.Cascade)
    //       .HasConstraintName("FK_RawMaterialHistory_RawMaterial");
    // });
    //
    // modelBuilder.Entity<RawMaterialInventory>(entity =>
    // {
    //   entity.ToTable("RawMaterialInventory");
    //
    //   entity.HasIndex(e => e.RawMaterialId, "IX_RawMaterialInventory_RawMaterialId");
    //
    //   entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
    //
    //   entity.HasOne(d => d.RawMaterial).WithMany(p => p.RawMaterialInventories)
    //       .HasForeignKey(d => d.RawMaterialId)
    //       .OnDelete(DeleteBehavior.Cascade)
    //       .HasConstraintName("FK_RawMaterialInventory_RawMaterial");
    // });
    //
    // modelBuilder.Entity<RawMaterialProvider>(entity =>
    // {
    //   entity.ToTable("RawMaterialProvider");
    //
    //   entity.HasIndex(e => e.ProviderId, "IX_RawMaterialProvider_ProviderId");
    //
    //   entity.HasIndex(e => e.RawMaterialId, "IX_RawMaterialProvider_RawMaterialId");
    //
    //   entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
    //   entity.Property(e => e.Price).HasColumnType("money");
    //
    //   entity.HasOne(d => d.Provider).WithMany(p => p.RawMaterialProviders)
    //       .HasForeignKey(d => d.ProviderId)
    //       .OnDelete(DeleteBehavior.Cascade)
    //       .HasConstraintName("FK_RawMaterialProvider_Provider");
    //
    //   entity.HasOne(d => d.RawMaterial).WithMany(p => p.RawMaterialProviders)
    //       .HasForeignKey(d => d.RawMaterialId)
    //       .OnDelete(DeleteBehavior.Cascade)
    //       .HasConstraintName("FK_RawMaterialProvider_RawMaterial");
    // });
    //
    // modelBuilder.Entity<RawMaterialType>(entity =>
    // {
    //   entity.ToTable("RawMaterialType");
    //
    //   entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
    // });
    //
    // modelBuilder.Entity<UnitMeasure>(entity =>
    // {
    //   entity.ToTable("UnitMeasure");
    //
    //   entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
    //   entity.Property(e => e.UnitName).HasMaxLength(50);
    // });

  }
}