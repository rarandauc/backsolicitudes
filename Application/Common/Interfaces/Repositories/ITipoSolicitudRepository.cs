using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface ITipoSolicitudRepository : IBaseRepository<TipoSolicitud, int>
{
    Task<TipoSolicitud?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoSolicitud>> GetActivosAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsCodigoAsync(string codigo, int? excludeId = null, CancellationToken cancellationToken = default);
}
