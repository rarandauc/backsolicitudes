using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Usuario> Usuarios { get; }
    DbSet<TipoSolicitud> TiposSolicitud { get; }
    DbSet<EstadoSolicitudEntity> EstadosSolicitud { get; }
    DbSet<Solicitud> Solicitudes { get; }
    DbSet<SolicitudHistorial> SolicitudesHistorial { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
