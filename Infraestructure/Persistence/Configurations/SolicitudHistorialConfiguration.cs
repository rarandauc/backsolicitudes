using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations;
public class SolicitudHistorialConfiguration : IEntityTypeConfiguration<SolicitudHistorial>
{
    public void Configure(EntityTypeBuilder<SolicitudHistorial> builder)
    {
        builder.ToTable("SolicitudesHistorial", "Audit");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("HistorialId");

        builder.Property(e => e.SolicitudId)
            .IsRequired();

        builder.Property(e => e.EstadoAnteriorId);

        builder.Property(e => e.EstadoNuevoId)
            .IsRequired();

        builder.Property(e => e.UsuarioId)
            .IsRequired();

        builder.Property(e => e.Comentario)
            .HasMaxLength(1000);

        builder.Property(e => e.FechaAccion)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.TipoAccion)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.DatosAnteriores)
            .HasColumnType("nvarchar(max)");

        builder.Property(e => e.DatosNuevos)
            .HasColumnType("nvarchar(max)");

       
        builder.HasIndex(e => new { e.SolicitudId, e.FechaAccion })
            .HasDatabaseName("IX_SolicitudesHistorial_SolicitudId_FechaAccion");

        
        builder.HasCheckConstraint("CK_SolicitudesHistorial_TipoAccion",
            "[TipoAccion] IN ('Insert', 'Update', 'Delete', 'Approve', 'Reject')");

       
        builder.HasOne(e => e.Solicitud)
            .WithMany(s => s.Historial)
            .HasForeignKey(e => e.SolicitudId)
            .HasConstraintName("FK_SolicitudesHistorial_Solicitud")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.EstadoAnterior)
            .WithMany()
            .HasForeignKey(e => e.EstadoAnteriorId)
            .HasConstraintName("FK_SolicitudesHistorial_EstadoAnterior")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.EstadoNuevo)
            .WithMany()
            .HasForeignKey(e => e.EstadoNuevoId)
            .HasConstraintName("FK_SolicitudesHistorial_EstadoNuevo")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Usuario)
            .WithMany()
            .HasForeignKey(e => e.UsuarioId)
            .HasConstraintName("FK_SolicitudesHistorial_Usuario")
            .OnDelete(DeleteBehavior.Restrict);
    }
}

