using Application.Common.Interfaces.Repositories;

namespace Application.Common.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUsuarioRepository Usuarios { get; }
    ITipoSolicitudRepository TiposSolicitud { get; }
    IEstadoSolicitudRepository EstadosSolicitud { get; }
    ISolicitudRepository Solicitudes { get; }
    ISolicitudHistorialRepository SolicitudesHistorial { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
