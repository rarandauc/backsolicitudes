using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations;
public class SolicitudConfiguration : IEntityTypeConfiguration<Solicitud>
{
    public void Configure(EntityTypeBuilder<Solicitud> builder)
    {
        builder.ToTable("Solicitudes", "Core");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("SolicitudId");

        builder.Property(e => e.NumeroSolicitud)
            .IsRequired()
            .HasMaxLength(20)
            .HasComputedColumnSql("('SOL-' + RIGHT('00000000' + CAST([SolicitudId] AS VARCHAR(8)), 8))", stored: true);

        builder.Property(e => e.TipoSolicitudId)
            .IsRequired();

        builder.Property(e => e.UsuarioSolicitanteId)
            .IsRequired();

        builder.Property(e => e.EstadoId)
            .IsRequired();

        builder.Property(e => e.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Descripcion)
            .HasMaxLength(1000);

        builder.Property(e => e.DatosEspecificos)
            .IsRequired()
            .HasColumnType("nvarchar(max)")
            .HasConversion(
                datos => datos.JsonValue,
                value => Domain.VO.DatosEspecificosSolicitud.Create(value));

        builder.Property(e => e.FechaSolicitud)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.FechaVencimiento)
            .HasColumnType("datetime2(7)");

        builder.Property(e => e.FechaRespuesta)
            .HasColumnType("datetime2(7)");

        builder.Property(e => e.UsuarioAprobadorId);

        builder.Property(e => e.ComentarioAprobador)
            .HasMaxLength(1000);

        builder.Property(e => e.Prioridad)
            .HasConversion<byte>()
            .HasDefaultValue(PrioridadSolicitud.Media);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true);

        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.FechaModificacion)
            .HasColumnType("datetime2(7)");

        builder.Property(e => e.UsuarioCreacion)
            .IsRequired();

        builder.Property(e => e.UsuarioModificacion);

        // Índices
        builder.HasIndex(e => new { e.TipoSolicitudId, e.EstadoId })
            .HasDatabaseName("IX_Solicitudes_TipoSolicitudId_EstadoId")
            .IncludeProperties(e => new { e.UsuarioSolicitanteId, e.FechaSolicitud, e.Titulo });

        builder.HasIndex(e => new { e.UsuarioSolicitanteId, e.FechaSolicitud })
            .HasDatabaseName("IX_Solicitudes_UsuarioSolicitante_FechaSolicitud")
            .HasFilter("[Activo] = 1");

        builder.HasIndex(e => new { e.EstadoId, e.Prioridad })
            .HasDatabaseName("IX_Solicitudes_Estado_Prioridad")
            .IncludeProperties(e => new { e.Id, e.Titulo, e.FechaSolicitud });

        builder.HasIndex(e => e.Id)
            .HasDatabaseName("IX_Solicitudes_DatosEspecificos")
            .IncludeProperties(e => e.DatosEspecificos);

        
        builder.HasCheckConstraint("CK_Solicitudes_DatosEspecificos",
            "ISJSON([DatosEspecificos]) = 1");

        builder.HasCheckConstraint("CK_Solicitudes_Prioridad",
            "[Prioridad] IN (1, 2, 3)");

        
        builder.HasOne(e => e.TipoSolicitud)
            .WithMany(t => t.Solicitudes)
            .HasForeignKey(e => e.TipoSolicitudId)
            .HasConstraintName("FK_Solicitudes_TipoSolicitud")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.UsuarioSolicitante)
            .WithMany(u => u.SolicitudesCreadas)
            .HasForeignKey(e => e.UsuarioSolicitanteId)
            .HasConstraintName("FK_Solicitudes_UsuarioSolicitante")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Estado)
            .WithMany(es => es.Solicitudes)
            .HasForeignKey(e => e.EstadoId)
            .HasConstraintName("FK_Solicitudes_Estado")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.UsuarioAprobador)
            .WithMany(u => u.SolicitudesAprobadas)
            .HasForeignKey(e => e.UsuarioAprobadorId)
            .HasConstraintName("FK_Solicitudes_UsuarioAprobador")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Historial)
            .WithOne(h => h.Solicitud)
            .HasForeignKey(h => h.SolicitudId)
            .HasConstraintName("FK_SolicitudesHistorial_Solicitud")
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Ignore(e => e.DomainEvents);
    }
}
