using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PAQMEX_API.Models.JPG;

public partial class JPGContext : DbContext
{
    public JPGContext()
    {
    }

    public JPGContext(DbContextOptions<JPGContext> options)
        : base(options)
    {
    }

    public virtual DbSet<deadlock> deadlocks { get; set; }

    public virtual DbSet<deadlock_chain> deadlock_chains { get; set; }

    public virtual DbSet<deadlock_graph> deadlock_graphs { get; set; }

    public virtual DbSet<registroConsulta> registroConsultas { get; set; }

    // La cadena de conexión se lee de appsettings.json (ConnectionStrings:JPG).
    // Program.cs la configura con AddDbContext; esto solo aplica si el contexto se crea sin opciones.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer("Name=ConnectionStrings:JPG");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<deadlock>(entity =>
        {
            entity.HasKey(e => e.RowNumber).HasName("PK__deadlock__AAAC09D8E6F4D7F0");

            entity.ToTable("deadlock");

            entity.Property(e => e.ApplicationName).HasMaxLength(128);
            entity.Property(e => e.BinaryData).HasColumnType("image");
            entity.Property(e => e.DatabaseName).HasMaxLength(128);
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.HostName).HasMaxLength(128);
            entity.Property(e => e.LoginName).HasMaxLength(128);
            entity.Property(e => e.LoginSid).HasColumnType("image");
            entity.Property(e => e.NTDomainName).HasMaxLength(128);
            entity.Property(e => e.NTUserName).HasMaxLength(128);
            entity.Property(e => e.ServerName).HasMaxLength(128);
            entity.Property(e => e.SessionLoginName).HasMaxLength(128);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.TextData).HasColumnType("ntext");
        });

        modelBuilder.Entity<deadlock_chain>(entity =>
        {
            entity.HasKey(e => e.RowNumber).HasName("PK__deadlock__AAAC09D8E00EA184");

            entity.ToTable("deadlock_chain");

            entity.Property(e => e.BinaryData).HasColumnType("image");
            entity.Property(e => e.DatabaseName).HasMaxLength(128);
            entity.Property(e => e.LoginSid).HasColumnType("image");
            entity.Property(e => e.ServerName).HasMaxLength(128);
            entity.Property(e => e.SessionLoginName).HasMaxLength(128);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.TextData).HasColumnType("ntext");
        });

        modelBuilder.Entity<deadlock_graph>(entity =>
        {
            entity.HasKey(e => e.RowNumber).HasName("PK__deadlock__AAAC09D814E03C8F");

            entity.ToTable("deadlock_graph");

            entity.Property(e => e.BinaryData).HasColumnType("image");
            entity.Property(e => e.LoginName).HasMaxLength(128);
            entity.Property(e => e.LoginSid).HasColumnType("image");
            entity.Property(e => e.ServerName).HasMaxLength(128);
            entity.Property(e => e.SessionLoginName).HasMaxLength(128);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.TextData).HasColumnType("ntext");
        });

        modelBuilder.Entity<registroConsulta>(entity =>
        {
            entity.HasKey(e => e.idRegistro).HasName("PK__registro__62FC8F58AA6C5D0B");

            entity.Property(e => e.consulta).IsUnicode(false);
            entity.Property(e => e.parametrosDeConsulta).IsUnicode(false);
            entity.Property(e => e.ip)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
