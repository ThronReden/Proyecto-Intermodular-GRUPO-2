using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using api.Models;

namespace api.Data;

public partial class FeriaContext : DbContext
{
    public FeriaContext(DbContextOptions<FeriaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administradores { get; set; }

    public virtual DbSet<Catalogo> Catalogos { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<Evaluacion> Evaluaciones { get; set; }

    public virtual DbSet<Jurado> Jurados { get; set; }

    public virtual DbSet<Participacion> Participaciones { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Publicacion> Publicaciones { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Visitante> Visitantes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador).HasName("PRIMARY");

            entity.HasOne(d => d.Usuario).WithOne(p => p.Administrador).HasConstraintName("administradores_ibfk_1");
        });

        modelBuilder.Entity<Catalogo>(entity =>
        {
            entity.HasKey(e => e.IdCatalogo).HasName("PRIMARY");

            entity.HasOne(d => d.Empresa).WithMany(p => p.Catalogos).HasConstraintName("catalogos_ibfk_1");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PRIMARY");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa).HasName("PRIMARY");

            entity.HasOne(d => d.Usuario).WithOne(p => p.Empresa).HasConstraintName("empresas_ibfk_1");
        });

        modelBuilder.Entity<Evaluacion>(entity =>
        {
            entity.HasKey(e => e.IdEvaluacion).HasName("PRIMARY");

            entity.HasOne(d => d.Jurado).WithMany(p => p.Evaluaciones).HasConstraintName("evaluaciones_ibfk_2");

            entity.HasOne(d => d.Participacion).WithMany(p => p.Evaluaciones).HasConstraintName("evaluaciones_ibfk_1");
        });

        modelBuilder.Entity<Jurado>(entity =>
        {
            entity.HasKey(e => e.IdJurado).HasName("PRIMARY");

            entity.HasOne(d => d.Visitante).WithOne(p => p.Jurado).HasConstraintName("jurados_ibfk_1");
        });

        modelBuilder.Entity<Participacion>(entity =>
        {
            entity.HasKey(e => e.IdParticipacion).HasName("PRIMARY");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Participaciones).HasConstraintName("participaciones_ibfk_2");

            entity.HasOne(d => d.Empresa).WithMany(p => p.Participaciones).HasConstraintName("participaciones_ibfk_1");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PRIMARY");

            entity.HasOne(d => d.Catalogo).WithMany(p => p.Productos).HasConstraintName("productos_ibfk_1");
        });

        modelBuilder.Entity<Publicacion>(entity =>
        {
            entity.HasKey(e => e.IdPublicacion).HasName("PRIMARY");

            entity.HasOne(d => d.Participacion).WithMany(p => p.Publicaciones).HasConstraintName("publicaciones_ibfk_1");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");
        });

        modelBuilder.Entity<Visitante>(entity =>
        {
            entity.HasKey(e => e.IdVisitante).HasName("PRIMARY");

            entity.HasOne(d => d.Usuario).WithOne(p => p.Visitante).HasConstraintName("visitantes_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
