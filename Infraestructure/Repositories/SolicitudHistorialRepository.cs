using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories;
public class SolicitudHistorialRepository : BaseRepository<SolicitudHistorial, long>, ISolicitudHistorialRepository
{
    public SolicitudHistorialRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<SolicitudHistorial>> GetBySolicitudIdAsync(long solicitudId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(h => h.Usuario)
            .Include(h => h.EstadoAnterior)
            .Include(h => h.EstadoNuevo)
            .Where(h => h.SolicitudId == solicitudId)
            .OrderByDescending(h => h.FechaAccion)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<SolicitudHistorial>> GetByUsuarioIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(h => h.Solicitud)
            .Include(h => h.EstadoAnterior)
            .Include(h => h.EstadoNuevo)
            .Where(h => h.UsuarioId == usuarioId)
            .OrderByDescending(h => h.FechaAccion)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<SolicitudHistorial>> GetByTipoAccionAsync(TipoAccionAuditoria tipoAccion, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(h => h.Solicitud)
            .Include(h => h.Usuario)
            .Include(h => h.EstadoAnterior)
            .Include(h => h.EstadoNuevo)
            .Where(h => h.TipoAccion == tipoAccion)
            .OrderByDescending(h => h.FechaAccion)
            .ToListAsync(cancellationToken);
    }
}
