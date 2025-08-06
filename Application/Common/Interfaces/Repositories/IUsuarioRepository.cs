using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;
public interface IUsuarioRepository : IBaseRepository<Usuario, int>
{
    Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default);
    Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<Usuario>> GetByDepartamentoAsync(string departamento, CancellationToken cancellationToken = default);
    Task<IEnumerable<Usuario>> GetSubordinadosAsync(int jefeId, CancellationToken cancellationToken = default);
    Task<bool> ExistsNombreUsuarioAsync(string nombreUsuario, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsEmailAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default);
}
