using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios", "Security");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("UsuarioId");

        builder.Property(e => e.NombreUsuario)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(255)
            .HasConversion(
                email => email.Value,
                value => Domain.VO.Email.Create(value));

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Departamento)
            .HasMaxLength(100);

        builder.Property(e => e.Cargo)
            .HasMaxLength(100);

        builder.Property(e => e.JefeInmediato);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true);

        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.FechaModificacion)
            .HasColumnType("datetime2(7)");

        // Índices
        builder.HasIndex(e => e.NombreUsuario)
            .IsUnique()
            .HasDatabaseName("UQ_Usuarios_NombreUsuario");

        builder.HasIndex(e => e.Email)
            .IsUnique()
            .HasDatabaseName("UQ_Usuarios_Email");

        // Relaciones
        //builder.HasOne(e => e.JefeInmediato)
        //    .WithMany(e => e.Subordinados)
        //    .HasForeignKey(e => e.JefeInmediatoId)
        //    .HasConstraintName("FK_Usuarios_JefeInmediato")
        //    .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.SolicitudesCreadas)
            .WithOne(s => s.UsuarioSolicitante)
            .HasForeignKey(s => s.UsuarioSolicitanteId)
            .HasConstraintName("FK_Solicitudes_UsuarioSolicitante")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.SolicitudesAprobadas)
            .WithOne(s => s.UsuarioAprobador)
            .HasForeignKey(s => s.UsuarioAprobadorId)
            .HasConstraintName("FK_Solicitudes_UsuarioAprobador")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
