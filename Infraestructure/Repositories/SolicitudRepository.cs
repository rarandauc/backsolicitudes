using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories;
public class SolicitudRepository : BaseRepository<Solicitud, long>, ISolicitudRepository
{
    public SolicitudRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Solicitud?> GetByNumeroSolicitudAsync(string numeroSolicitud, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.TipoSolicitud)
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.Estado)
            .Include(s => s.UsuarioAprobador)
            .FirstOrDefaultAsync(s => s.NumeroSolicitud == numeroSolicitud && s.Activo, cancellationToken);
    }

    public async Task<IEnumerable<Solicitud>> GetByUsuarioSolicitanteAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.TipoSolicitud)
            .Include(s => s.Estado)
            .Where(s => s.UsuarioSolicitanteId == usuarioId && s.Activo)
            .OrderByDescending(s => s.FechaSolicitud)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Solicitud>> GetByTipoSolicitudAsync(int tipoSolicitudId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.Estado)
            .Where(s => s.TipoSolicitudId == tipoSolicitudId && s.Activo)
            .OrderByDescending(s => s.FechaSolicitud)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Solicitud>> GetByEstadoAsync(int estadoId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.TipoSolicitud)
            .Include(s => s.UsuarioSolicitante)
            .Where(s => s.EstadoId == estadoId && s.Activo)
            .OrderByDescending(s => s.FechaSolicitud)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Solicitud>> GetPendientesAprobacionAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.TipoSolicitud)
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.Estado)
            .Where(s => s.EstadoId == 2 && s.Activo) // Estado Pendiente
            .OrderBy(s => s.Prioridad)
            .ThenBy(s => s.FechaSolicitud)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Solicitud>> GetVencidasAsync(CancellationToken cancellationToken = default)
    {
        var fechaActual = DateTime.UtcNow;
        return await _dbSet
            .Include(s => s.TipoSolicitud)
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.Estado)
            .Where(s => s.FechaVencimiento.HasValue &&
                       s.FechaVencimiento.Value < fechaActual &&
                       s.EstadoId == 2 && // Pendiente
                       s.Activo)
            .OrderBy(s => s.FechaVencimiento)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Solicitud> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        int? usuarioSolicitanteId = null,
        int? tipoSolicitudId = null,
        int? estadoId = null,
        DateTime? fechaInicio = null,
        DateTime? fechaFin = null,
        PrioridadSolicitud? prioridad = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(s => s.TipoSolicitud)
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.Estado)
            .Include(s => s.UsuarioAprobador)
            .Where(s => s.Activo);

        // Aplicar filtros
        if (usuarioSolicitanteId.HasValue)
            query = query.Where(s => s.UsuarioSolicitanteId == usuarioSolicitanteId.Value);

        if (tipoSolicitudId.HasValue)
            query = query.Where(s => s.TipoSolicitudId == tipoSolicitudId.Value);

        if (estadoId.HasValue)
            query = query.Where(s => s.EstadoId == estadoId.Value);

        if (fechaInicio.HasValue)
            query = query.Where(s => s.FechaSolicitud.Date >= fechaInicio.Value.Date);

        if (fechaFin.HasValue)
            query = query.Where(s => s.FechaSolicitud.Date <= fechaFin.Value.Date);

        if (prioridad.HasValue)
            query = query.Where(s => s.Prioridad == prioridad.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(s =>
                s.Titulo.ToLower().Contains(searchTerm) ||
                s.NumeroSolicitud.ToLower().Contains(searchTerm) ||
                s.UsuarioSolicitante.Nombre.ToLower().Contains(searchTerm) ||
                s.UsuarioSolicitante.Apellido.ToLower().Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(s => s.FechaSolicitud)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public override async Task<Solicitud?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.TipoSolicitud)
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.Estado)
            .Include(s => s.UsuarioAprobador)
            .Include(s => s.Historial)
                .ThenInclude(h => h.Usuario)
            .Include(s => s.Historial)
                .ThenInclude(h => h.EstadoAnterior)
            .Include(s => s.Historial)
                .ThenInclude(h => h.EstadoNuevo)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }
}
