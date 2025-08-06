using Domain.Entities;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;
public interface ISolicitudRepository : IBaseRepository<Solicitud, long>
{
    Task<Solicitud?> GetByNumeroSolicitudAsync(string numeroSolicitud, CancellationToken cancellationToken = default);
    Task<IEnumerable<Solicitud>> GetByUsuarioSolicitanteAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Solicitud>> GetByTipoSolicitudAsync(int tipoSolicitudId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Solicitud>> GetByEstadoAsync(int estadoId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Solicitud>> GetPendientesAprobacionAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Solicitud>> GetVencidasAsync(CancellationToken cancellationToken = default);

    Task<(IEnumerable<Solicitud> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        int? usuarioSolicitanteId = null,
        int? tipoSolicitudId = null,
        int? estadoId = null,
        DateTime? fechaInicio = null,
        DateTime? fechaFin = null,
        PrioridadSolicitud? prioridad = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
}
