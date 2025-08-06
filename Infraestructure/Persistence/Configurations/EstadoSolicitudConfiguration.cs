using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations;
public class EstadoSolicitudConfiguration : IEntityTypeConfiguration<EstadoSolicitudEntity>
{
    public void Configure(EntityTypeBuilder<EstadoSolicitudEntity> builder)
    {
        builder.ToTable("EstadosSolicitud", "Config");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("EstadoId");

        builder.Property(e => e.Codigo)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Descripcion)
            .HasMaxLength(255);

        builder.Property(e => e.Color)
            .HasMaxLength(7);

        builder.Property(e => e.Orden)
            .HasDefaultValue(0);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true);

        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("GETUTCDATE()");

        // Índices
        builder.HasIndex(e => e.Codigo)
            .IsUnique()
            .HasDatabaseName("UQ_EstadosSolicitud_Codigo");

        // Relaciones
        builder.HasMany(e => e.Solicitudes)
            .WithOne(s => s.Estado)
            .HasForeignKey(s => s.EstadoId)
            .HasConstraintName("FK_Solicitudes_Estado")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
