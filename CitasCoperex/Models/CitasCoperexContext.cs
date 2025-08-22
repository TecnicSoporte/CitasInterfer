using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Models;

public partial class CitasCoperexContext : DbContext
{
    public CitasCoperexContext()
    {
    }

    public CitasCoperexContext(DbContextOptions<CitasCoperexContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cita> Citas { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<FormulariosGenerado> FormulariosGenerados { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    public virtual DbSet<HorarioVentanilla> HorarioVentanillas { get; set; }

    public virtual DbSet<Vendedor> Vendedors { get; set; }

    public virtual DbSet<Ventanilla> Ventanillas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=CitasCoperexCon");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cita>(entity =>
        {
            entity.HasIndex(e => e.IdCliente, "IX_Citas_IdCliente");

            entity.HasIndex(e => e.IdHorarioVentanilla, "IX_Citas_IdHorarioVentanilla");

            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Observaciones).HasMaxLength(500);

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Citas_Cliente");

            entity.HasOne(d => d.IdHorarioVentanillaNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdHorarioVentanilla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Citas_HorarioVentanilla");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Cliente");

            entity.Property(e => e.Cui)
                .HasMaxLength(13)
                .IsFixedLength()
                .HasColumnName("CUI");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<FormulariosGenerado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Formular__3214EC070AA56555");

            entity.HasIndex(e => e.Token, "UQ_FormulariosGenerados_Token").IsUnique();

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Token).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.FormulariosGenerados)
                .HasForeignKey(d => d.IdCita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FormulariosGenerados_Citas");
        });

        modelBuilder.Entity<HorarioVentanilla>(entity =>
        {
            entity.ToTable("HorarioVentanilla");

            entity.HasIndex(e => e.IdHorario, "IX_HorarioVentanilla_IdHorario");

            entity.HasIndex(e => e.IdVentanilla, "IX_HorarioVentanilla_IdVentanilla");

            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdHorarioNavigation).WithMany(p => p.HorarioVentanillas)
                .HasForeignKey(d => d.IdHorario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HorarioVentanilla_Horario");

            entity.HasOne(d => d.IdVentanillaNavigation).WithMany(p => p.HorarioVentanillas)
                .HasForeignKey(d => d.IdVentanilla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HorarioVentanilla_Ventanilla");
        });

        modelBuilder.Entity<Vendedor>(entity =>
        {
            entity.ToTable("Vendedor");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Ventanilla>(entity =>
        {
            entity.HasIndex(e => e.IdVendedor, "IX_Ventanillas_IdVendedor");

            entity.Property(e => e.Estado).HasDefaultValue(true);

            entity.HasOne(d => d.IdVendedorNavigation).WithMany(p => p.Ventanillas)
                .HasForeignKey(d => d.IdVendedor)
                .HasConstraintName("FK_Ventanillas_Vendedor");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
