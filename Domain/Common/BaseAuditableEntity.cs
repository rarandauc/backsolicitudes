namespace Domain.Common;
public abstract class BaseAuditableEntity<TId> : BaseEntity<TId>
{
    public int UsuarioCreacion { get; set; }
    public int? UsuarioModificacion { get; set; }
}
