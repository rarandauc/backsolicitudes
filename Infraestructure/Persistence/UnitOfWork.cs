using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infraestructure.Persistence;
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    private IUsuarioRepository? _usuarios;
    private ITipoSolicitudRepository? _tiposSolicitud;
    private IEstadoSolicitudRepository? _estadosSolicitud;
    private ISolicitudRepository? _solicitudes;
    private ISolicitudHistorialRepository? _solicitudesHistorial;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IUsuarioRepository Usuarios =>
        _usuarios ??= new UsuarioRepository(_context);

    public ITipoSolicitudRepository TiposSolicitud =>
        _tiposSolicitud ??= new TipoSolicitudRepository(_context);

    public IEstadoSolicitudRepository EstadosSolicitud =>
        _estadosSolicitud ??= new EstadoSolicitudRepository(_context);

    public ISolicitudRepository Solicitudes =>
        _solicitudes ??= new SolicitudRepository(_context);

    public ISolicitudHistorialRepository SolicitudesHistorial =>
        _solicitudesHistorial ??= new SolicitudHistorialRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
