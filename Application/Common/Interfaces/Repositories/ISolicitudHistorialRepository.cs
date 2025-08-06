using Domain.Entities;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface ISolicitudHistorialRepository : IBaseRepository<SolicitudHistorial, long>
{
    Task<IEnumerable<SolicitudHistorial>> GetBySolicitudIdAsync(long solicitudId, CancellationToken cancellationToken = default);
    Task<IEnumerable<SolicitudHistorial>> GetByUsuarioIdAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<IEnumerable<SolicitudHistorial>> GetByTipoAccionAsync(TipoAccionAuditoria tipoAccion, CancellationToken cancellationToken = default);
}
