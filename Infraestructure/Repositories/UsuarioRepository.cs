using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories;
public class UsuarioRepository : BaseRepository<Usuario, int>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.JefeInmediato)
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario && u.Activo, cancellationToken);
    }

    public async Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.JefeInmediato)
            .FirstOrDefaultAsync(u => u.Email.Value == email && u.Activo, cancellationToken);
    }

    public async Task<IEnumerable<Usuario>> GetByDepartamentoAsync(string departamento, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.JefeInmediato)
            .Where(u => u.Departamento == departamento && u.Activo)
            .OrderBy(u => u.Nombre)
            .ThenBy(u => u.Apellido)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Usuario>> GetSubordinadosAsync(int jefeId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.JefeInmediatoId == jefeId && u.Activo)
            .OrderBy(u => u.Nombre)
            .ThenBy(u => u.Apellido)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsNombreUsuarioAsync(string nombreUsuario, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(u => u.NombreUsuario == nombreUsuario);

        if (excludeId.HasValue)
            query = query.Where(u => u.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsEmailAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(u => u.Email.Value == email);

        if (excludeId.HasValue)
            query = query.Where(u => u.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public override async Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.JefeInmediato)
            .Include(u => u.Subordinados)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}
