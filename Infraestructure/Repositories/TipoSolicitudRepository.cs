using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories;
public class TipoSolicitudRepository : BaseRepository<TipoSolicitud, int>, ITipoSolicitudRepository
{
    public TipoSolicitudRepository(ApplicationDbContext context) : base(context) { }

    public async Task<TipoSolicitud?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(t => t.Codigo == codigo, cancellationToken);
    }

    public async Task<IEnumerable<TipoSolicitud>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.Activo)
            .OrderBy(t => t.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsCodigoAsync(string codigo, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(t => t.Codigo == codigo);

        if (excludeId.HasValue)
            query = query.Where(t => t.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}