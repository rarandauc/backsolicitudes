using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;
public interface IEstadoSolicitudRepository : IBaseRepository<EstadoSolicitudEntity, int>
{
    Task<EstadoSolicitudEntity?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<IEnumerable<EstadoSolicitudEntity>> GetActivosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<EstadoSolicitudEntity>> GetOrdenadosAsync(CancellationToken cancellationToken = default);
}

