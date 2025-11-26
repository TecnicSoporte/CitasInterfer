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

    public virtual DbSet<ControlCitasVendedore> ControlCitasVendedores { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<Encuestum> Encuesta { get; set; }

    public virtual DbSet<EstadoCivil> EstadoCivils { get; set; }

    public virtual DbSet<FormulariosGenerado> FormulariosGenerados { get; set; }

    public virtual DbSet<Genero> Generos { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    public virtual DbSet<HorarioVentanilla> HorarioVentanillas { get; set; }

    public virtual DbSet<Municipio> Municipios { get; set; }

    public virtual DbSet<Nacionalidad> Nacionalidads { get; set; }

    public virtual DbSet<OpcionRespuestaCondicion> OpcionRespuestaCondicions { get; set; }

    public virtual DbSet<OpcionRespuestum> OpcionRespuesta { get; set; }

    public virtual DbSet<Preguntum> Pregunta { get; set; }

    public virtual DbSet<RespuestaDetalle> RespuestaDetalles { get; set; }

    public virtual DbSet<RespuestaEncuestum> RespuestaEncuesta { get; set; }

    public virtual DbSet<RespuestaMultiple> RespuestaMultiples { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<TipoIdentificacion> TipoIdentificacions { get; set; }

    public virtual DbSet<TipoPreguntum> TipoPregunta { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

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

        modelBuilder.Entity<ControlCitasVendedore>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CONTROL_CITAS_VENDEDORES");

            entity.Property(e => e.Cui)
                .HasMaxLength(13)
                .IsFixedLength()
                .HasColumnName("CUI");
            entity.Property(e => e.EmailCliente).HasMaxLength(100);
            entity.Property(e => e.ImprimirFormulario).HasMaxLength(71);
            entity.Property(e => e.NombreCliente).HasMaxLength(100);
            entity.Property(e => e.NombreVendedor).HasMaxLength(100);
            entity.Property(e => e.TelefonoCliente).HasMaxLength(20);
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.IdDepartamento);

            entity.ToTable("Departamento");

            entity.Property(e => e.NombreDepartamento).HasMaxLength(150);

            entity.HasOne(d => d.IdNacionalidadNavigation).WithMany(p => p.Departamentos)
                .HasForeignKey(d => d.IdNacionalidad)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Departamento_Nacionalidad");
        });

        modelBuilder.Entity<Encuestum>(entity =>
        {
            entity.HasKey(e => e.IdEncuesta);

            entity.HasIndex(e => e.Activa, "IX_Encuesta_Activa");

            entity.HasIndex(e => e.FechaFin, "IX_Encuesta_FechaFin");

            entity.HasIndex(e => e.FechaInicio, "IX_Encuesta_FechaInicio");

            entity.Property(e => e.FechaActualiacion).HasColumnType("datetime");
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.Titulo).HasMaxLength(250);
        });

        modelBuilder.Entity<EstadoCivil>(entity =>
        {
            entity.HasKey(e => e.IdEstadoCivil).HasName("PK__EstadoCi__889DE1B2124E8754");

            entity.ToTable("EstadoCivil");

            entity.Property(e => e.NombreEstadoCivil).HasMaxLength(50);
        });

        modelBuilder.Entity<FormulariosGenerado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Formular__3214EC070AA56555");

            entity.HasIndex(e => e.IdCita, "IX_FormulariosGenerados_IdCita");

            entity.HasIndex(e => e.Token, "UQ_FormulariosGenerados_Token").IsUnique();

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Token).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.FormulariosGenerados)
                .HasForeignKey(d => d.IdCita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FormulariosGenerados_Citas");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero);

            entity.ToTable("Genero");

            entity.Property(e => e.NombreGenero).HasMaxLength(50);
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

        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.HasKey(e => e.IdMunicipio);

            entity.ToTable("Municipio");

            entity.HasIndex(e => e.IdDepartamento, "IX_Municipio_Departamento");

            entity.Property(e => e.NombreMunicipio).HasMaxLength(150);

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.Municipios)
                .HasForeignKey(d => d.IdDepartamento)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Municipio_Departamento");
        });

        modelBuilder.Entity<Nacionalidad>(entity =>
        {
            entity.HasKey(e => e.IdNacionalidad);

            entity.ToTable("Nacionalidad");

            entity.Property(e => e.NombrePais).HasMaxLength(150);
        });

        modelBuilder.Entity<OpcionRespuestaCondicion>(entity =>
        {
            entity.HasKey(e => e.IdOpcionRespuestaCondicion).HasName("PK__OpcionRe__B81DD5AE44AF9FCD");

            entity.ToTable("OpcionRespuestaCondicion");

            entity.HasIndex(e => e.IdOpcionRespuesta, "IX_OpcionRespuestaCondicion_Opcion");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.TipoAccion)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdOpcionRespuestaNavigation).WithMany(p => p.OpcionRespuestaCondicions)
                .HasForeignKey(d => d.IdOpcionRespuesta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OpcionRespuestaCondicion_OpcionRespuesta");

            entity.HasOne(d => d.IdPreguntaDestinoNavigation).WithMany(p => p.OpcionRespuestaCondicions)
                .HasForeignKey(d => d.IdPreguntaDestino)
                .HasConstraintName("FK_OpcionRespuestaCondicion_PreguntaDestino");
        });

        modelBuilder.Entity<OpcionRespuestum>(entity =>
        {
            entity.HasKey(e => e.IdOpcionRespuesta);

            entity.Property(e => e.TextoOpcion).HasMaxLength(255);

            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.OpcionRespuesta)
                .HasForeignKey(d => d.IdPregunta)
                .HasConstraintName("FK_OpcionRespuesta_Pregunta");
        });

        modelBuilder.Entity<Preguntum>(entity =>
        {
            entity.HasKey(e => e.IdPregunta);

            entity.HasIndex(e => new { e.IdEncuesta, e.OrdenPregunta }, "IX_Pregunta_OrdenPregunta");

            entity.Property(e => e.EsCondicional).HasDefaultValue(false);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.TextoPregunta).HasMaxLength(500);

            entity.HasOne(d => d.IdEncuestaNavigation).WithMany(p => p.Pregunta)
                .HasForeignKey(d => d.IdEncuesta)
                .HasConstraintName("FK_Pregunta_Encuesta");

            entity.HasOne(d => d.IdTipoPreguntaNavigation).WithMany(p => p.Pregunta)
                .HasForeignKey(d => d.IdTipoPregunta)
                .HasConstraintName("FK_Pregunta_TipoPregunta");
        });

        modelBuilder.Entity<RespuestaDetalle>(entity =>
        {
            entity.HasKey(e => e.IdRespuestaDetalle);

            entity.ToTable("RespuestaDetalle");

            entity.Property(e => e.FechaRespuesta)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdOpcionNavigation).WithMany(p => p.RespuestaDetalles)
                .HasForeignKey(d => d.IdOpcion)
                .HasConstraintName("FK_RespuestaDetalle_OpcionRespuesta");

            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.RespuestaDetalles)
                .HasForeignKey(d => d.IdPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RespuestaDetalle_Pregunta");

            entity.HasOne(d => d.IdRespuestaEncuestaNavigation).WithMany(p => p.RespuestaDetalles)
                .HasForeignKey(d => d.IdRespuestaEncuesta)
                .HasConstraintName("FK_RespuestaDetalle_RespuestaEncuesta");
        });

        modelBuilder.Entity<RespuestaEncuestum>(entity =>
        {
            entity.HasKey(e => e.IdRespuestaEncuesta);

            entity.Property(e => e.FechaRealizacion).HasColumnType("datetime");
            entity.Property(e => e.NumeroIdentificacion).HasMaxLength(50);

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.RespuestaEncuesta)
                .HasForeignKey(d => d.IdDepartamento)
                .HasConstraintName("FK_RespuestaEncuesta_Departamento");

            entity.HasOne(d => d.IdEncuestaNavigation).WithMany(p => p.RespuestaEncuesta)
                .HasForeignKey(d => d.IdEncuesta)
                .HasConstraintName("FK_RespuestaEncuesta_Encuesta");

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.RespuestaEncuesta)
                .HasForeignKey(d => d.IdGenero)
                .HasConstraintName("FK_RespuestaEncuesta_Genero");

            entity.HasOne(d => d.IdMunicipioNavigation).WithMany(p => p.RespuestaEncuesta)
                .HasForeignKey(d => d.IdMunicipio)
                .HasConstraintName("FK_RespuestaEncuesta_Municipio");

            entity.HasOne(d => d.IdNacionalidadNavigation).WithMany(p => p.RespuestaEncuesta)
                .HasForeignKey(d => d.IdNacionalidad)
                .HasConstraintName("FK_RespuestaEncuesta_Nacionalidad");

            entity.HasOne(d => d.IdTipoDocuementoIdentificacionNavigation).WithMany(p => p.RespuestaEncuesta)
                .HasForeignKey(d => d.IdTipoDocuementoIdentificacion)
                .HasConstraintName("FK_RespuestaEncuesta_Tipo_Identificacion");
        });

        modelBuilder.Entity<RespuestaMultiple>(entity =>
        {
            entity.HasKey(e => e.IdRespuestaMultiple);

            entity.ToTable("RespuestaMultiple");

            entity.HasIndex(e => new { e.IdRespuestaDetalle, e.IdOpcion }, "UQ_RespuestaMultiple_Unica").IsUnique();

            entity.HasOne(d => d.IdOpcionNavigation).WithMany(p => p.RespuestaMultiples)
                .HasForeignKey(d => d.IdOpcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RespuestaMultiple_OpcionRespuesta");

            entity.HasOne(d => d.IdRespuestaDetalleNavigation).WithMany(p => p.RespuestaMultiples)
                .HasForeignKey(d => d.IdRespuestaDetalle)
                .HasConstraintName("FK_RespuestaMultiple_RespuestaDetalle");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__2A49584C22C02C5A");

            entity.ToTable("Rol");

            entity.Property(e => e.DescripcionRol).HasMaxLength(255);
            entity.Property(e => e.NombreRol).HasMaxLength(100);
        });

        modelBuilder.Entity<TipoIdentificacion>(entity =>
        {
            entity.HasKey(e => e.IdTipoIdentificacion);

            entity.ToTable("Tipo_Identificacion");

            entity.Property(e => e.DescripcionIdentificacion).HasMaxLength(250);
            entity.Property(e => e.NombreIdentificacion).HasMaxLength(100);
        });

        modelBuilder.Entity<TipoPreguntum>(entity =>
        {
            entity.HasKey(e => e.IdTipoPregunta);

            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.NombreTipoPregunta).HasMaxLength(100);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF977C809790");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Correo, "IX_Usuario_Correo");

            entity.HasIndex(e => e.Dpi, "IX_Usuario_DPI").HasFilter("([DPI] IS NOT NULL)");

            entity.HasIndex(e => e.EstadoCivil, "IX_Usuario_EstadoCivil");

            entity.HasIndex(e => e.Genero, "IX_Usuario_Genero");

            entity.HasIndex(e => new { e.PrimerNombre, e.PrimerApellido }, "IX_Usuario_Nombres");

            entity.HasIndex(e => e.Rol, "IX_Usuario_Rol");

            entity.HasIndex(e => e.Correo, "UQ__Usuario__60695A191735D38C").IsUnique();

            entity.HasIndex(e => e.Dpi, "UQ__Usuario__C035891FA6ACE1CA").IsUnique();

            entity.Property(e => e.Correo).HasMaxLength(256);
            entity.Property(e => e.Dpi)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DPI");
            entity.Property(e => e.FechaNacimiento).HasColumnType("datetime");
            entity.Property(e => e.Nit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PrimerApellido).HasMaxLength(150);
            entity.Property(e => e.PrimerNombre).HasMaxLength(150);
            entity.Property(e => e.SegundoApellido).HasMaxLength(150);
            entity.Property(e => e.SegundoNombre).HasMaxLength(150);

            entity.HasOne(d => d.EstadoCivilNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.EstadoCivil)
                .HasConstraintName("FK_Usuario_EstadoCivil");

            entity.HasOne(d => d.GeneroNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Genero)
                .HasConstraintName("FK_Usuario_Genero");

            entity.HasOne(d => d.RolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Rol)
                .HasConstraintName("FK_Usuario_Rol");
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
