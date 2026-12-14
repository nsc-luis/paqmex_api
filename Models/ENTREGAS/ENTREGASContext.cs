using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PAQMEX_API.Models.ENTREGAS;

public partial class ENTREGASContext : DbContext
{
    public ENTREGASContext()
    {
    }

    public ENTREGASContext(DbContextOptions<ENTREGASContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TB_COMANDADET> TB_COMANDADETs { get; set; }

    public virtual DbSet<TB_COMANDum> TB_COMANDAs { get; set; }

    public virtual DbSet<tb_archivos_entrega> tb_archivos_entregas { get; set; }

    public virtual DbSet<tb_archivos_entrega_tipo> tb_archivos_entrega_tipos { get; set; }

    public virtual DbSet<tb_firmas_entrega> tb_firmas_entregas { get; set; }

    // La cadena de conexión se lee de appsettings.json (ConnectionStrings:ENTREGAS).
    // Program.cs la configura con AddDbContext; esto solo aplica si el contexto se crea sin opciones.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer("Name=ConnectionStrings:ENTREGAS");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TB_COMANDADET>(entity =>
        {
            entity.HasKey(e => e.cve_comandaDet);

            entity.ToTable("TB_COMANDADET");

            entity.Property(e => e.KgsReal).HasDefaultValue(0.0);
            entity.Property(e => e.KgsVolTot).HasDefaultValue(0.0);
            entity.Property(e => e.alto).HasDefaultValue(0.0);
            entity.Property(e => e.ancho).HasDefaultValue(0.0);
            entity.Property(e => e.cantidad).HasDefaultValue(0);
            entity.Property(e => e.contenido)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.cve_comanda).HasDefaultValue(0L);
            entity.Property(e => e.cve_empaque).HasDefaultValue(0);
            entity.Property(e => e.desc_empaque)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.largo).HasDefaultValue(0.0);
        });

        modelBuilder.Entity<TB_COMANDum>(entity =>
        {
            entity.HasKey(e => e.cve_comanda);

            entity.ToTable("TB_COMANDA");

            entity.Property(e => e.Camara).HasDefaultValue(0L);
            entity.Property(e => e.Condiciones)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MciaCondicion).HasDefaultValue(false);
            entity.Property(e => e.cve_camion).HasDefaultValue(0);
            entity.Property(e => e.cve_operador).HasDefaultValue(0);
            entity.Property(e => e.cve_usuario).HasDefaultValue(0);
            entity.Property(e => e.estibable).HasDefaultValue(false);
            entity.Property(e => e.fecha).HasColumnType("datetime");
            entity.Property(e => e.foto).HasColumnType("image");
            entity.Property(e => e.nom_operador)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.nom_usuario)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.rampa).HasDefaultValue(0L);
            entity.Property(e => e.recoleccion).HasDefaultValue(false);
        });

        modelBuilder.Entity<tb_archivos_entrega>(entity =>
        {
            entity.HasKey(e => e.cve_archivo);

            entity.ToTable("tb_archivos_entrega");

            entity.Property(e => e.archivo_imagen).HasColumnType("image");
            entity.Property(e => e.cve_tipo).HasDefaultValue(0L);
            entity.Property(e => e.fecha_creacion).HasColumnType("datetime");
            entity.Property(e => e.fecha_modificacion).HasColumnType("datetime");
            entity.Property(e => e.firma_recibido)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.numero_imagen).HasDefaultValue(1L);
        });

        modelBuilder.Entity<tb_archivos_entrega_tipo>(entity =>
        {
            entity.HasKey(e => e.cve_tipo);

            entity.Property(e => e.cve_tipo).ValueGeneratedNever();
            entity.Property(e => e.estatus).HasDefaultValue((byte)1);
            entity.Property(e => e.fecha_creacion).HasColumnType("datetime");
            entity.Property(e => e.fecha_modificacion).HasColumnType("datetime");
            entity.Property(e => e.nombre_tipo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.orden).HasDefaultValue(0);
        });

        modelBuilder.Entity<tb_firmas_entrega>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_firmas_entrega");

            entity.Property(e => e.estatus).HasDefaultValue((byte)1);
            entity.Property(e => e.fecha_creacion).HasColumnType("datetime");
            entity.Property(e => e.fecha_modificacion).HasColumnType("datetime");
            entity.Property(e => e.firma_recibido)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
