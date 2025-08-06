using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories;

public class EstadoSolicitudRepository : BaseRepository<EstadoSolicitudEntity, int>, IEstadoSolicitudRepository
{
    public EstadoSolicitudRepository(ApplicationDbContext context) : base(context) { }

    public async Task<EstadoSolicitudEntity?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Codigo == codigo, cancellationToken);
    }

    public async Task<IEnumerable<EstadoSolicitudEntity>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(e => e.Activo)
            .OrderBy(e => e.Orden)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EstadoSolicitudEntity>> GetOrdenadosAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .OrderBy(e => e.Orden)
            .ToListAsync(cancellationToken);
    }
}
