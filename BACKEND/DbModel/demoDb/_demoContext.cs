using Microsoft.EntityFrameworkCore;
using Mvc.Api.DbModel;
using System;
using System.Collections.Generic;

namespace DbModel.demoDb;

public partial class _demoContext : DbContext
{
    public _demoContext()
    {
    }

    public _demoContext(DbContextOptions<_demoContext> options)
        : base(options)
    {
    }

    // Cambiado de Auto -> Pez
    public virtual DbSet<Pez> Pez { get; set; }

    // Cambiado de AutoMarca -> CategoriaPez
    public virtual DbSet<CategoriaPez> CategoriaPez { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseMySql("name=demoDb", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.45-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        // Configuración para la tabla Pez
        modelBuilder.Entity<Pez>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.DateCreated).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DateUpdate).ValueGeneratedOnAddOrUpdate();

            // Configuración de la relación con CategoriaPez
            entity.HasOne<CategoriaPez>()
                .WithMany()
                .HasForeignKey(d => d.IdCategoria) // Nombre de la FK actualizada
                .OnDelete(DeleteBehavior.Cascade)    // Según el SQL: ON DELETE CASCADE
                .HasConstraintName("fk_pez_categoria");
        });

        // Configuración para la tabla CategoriaPez
        modelBuilder.Entity<CategoriaPez>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.DateCreated).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DateUpdate).ValueGeneratedOnAddOrUpdate();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}