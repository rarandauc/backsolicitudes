using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations;

public class TipoSolicitudConfiguration : IEntityTypeConfiguration<TipoSolicitud>
{
    public void Configure(EntityTypeBuilder<TipoSolicitud> builder)
    {
        builder.ToTable("TiposSolicitud", "Config");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("TipoSolicitudId");

        builder.Property(e => e.Codigo)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Descripcion)
            .HasMaxLength(500);

        builder.Property(e => e.JsonSchema)
            .HasColumnType("nvarchar(max)");

        builder.Property(e => e.RequiereAprobacion)
            .HasDefaultValue(true);

        builder.Property(e => e.DiasMaximosRespuesta)
            .HasDefaultValue(5);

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

        
        builder.HasIndex(e => e.Codigo)
            .IsUnique()
            .HasDatabaseName("UQ_TiposSolicitud_Codigo");

        
        builder.HasCheckConstraint("CK_TiposSolicitud_JsonSchema",
            "[JsonSchema] IS NULL OR ISJSON([JsonSchema]) = 1");

       
        builder.HasMany(e => e.Solicitudes)
            .WithOne(s => s.TipoSolicitud)
            .HasForeignKey(s => s.TipoSolicitudId)
            .HasConstraintName("FK_Solicitudes_TipoSolicitud")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
