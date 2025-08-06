using Domain.Common;
using Domain.VO;

namespace Domain.Entities;
public class Usuario : BaseEntity<int>
{
    public string NombreUsuario { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public string Nombre { get; private set; } = string.Empty;
    public string Apellido { get; private set; } = string.Empty;
    public string? Departamento { get; private set; }
    public string? Cargo { get; private set; }
    public int? JefeInmediatoId { get; private set; }

   
    public virtual Usuario? JefeInmediato { get; private set; }
    public virtual ICollection<Usuario> Subordinados { get; private set; } = new List<Usuario>();
    public virtual ICollection<Solicitud> SolicitudesCreadas { get; private set; } = new List<Solicitud>();
    public virtual ICollection<Solicitud> SolicitudesAprobadas { get; private set; } = new List<Solicitud>();

    private Usuario() { } 

    public Usuario(
        string nombreUsuario,
        Email email,
        string nombre,
        string apellido,
        string? departamento = null,
        string? cargo = null,
        int? jefeInmediatoId = null)
    {
        NombreUsuario = ValidarNombreUsuario(nombreUsuario);
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Nombre = ValidarNombre(nombre);
        Apellido = ValidarApellido(apellido);
        Departamento = departamento;
        Cargo = cargo;
        JefeInmediatoId = jefeInmediatoId;
    }

    public void ActualizarInformacion(
        string nombre,
        string apellido,
        string? departamento,
        string? cargo)
    {
        Nombre = ValidarNombre(nombre);
        Apellido = ValidarApellido(apellido);
        Departamento = departamento;
        Cargo = cargo;
        FechaModificacion = DateTime.UtcNow;
    }

    public void AsignarJefe(int jefeInmediatoId)
    {
        if (jefeInmediatoId == Id)
            throw new InvalidOperationException("Un usuario no puede ser su propio jefe");

        JefeInmediatoId = jefeInmediatoId;
        FechaModificacion = DateTime.UtcNow;
    }

    public string NombreCompleto => $"{Nombre} {Apellido}";

    private static string ValidarNombreUsuario(string nombreUsuario)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ArgumentException("El nombre de usuario no puede estar vacío", nameof(nombreUsuario));

        if (nombreUsuario.Length > 100)
            throw new ArgumentException("El nombre de usuario no puede exceder 100 caracteres", nameof(nombreUsuario));

        return nombreUsuario.Trim();
    }

    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío", nameof(nombre));

        if (nombre.Length > 100)
            throw new ArgumentException("El nombre no puede exceder 100 caracteres", nameof(nombre));

        return nombre.Trim();
    }

    private static string ValidarApellido(string apellido)
    {
        if (string.IsNullOrWhiteSpace(apellido))
            throw new ArgumentException("El apellido no puede estar vacío", nameof(apellido));

        if (apellido.Length > 100)
            throw new ArgumentException("El apellido no puede exceder 100 caracteres", nameof(apellido));

        return apellido.Trim();
    }
}
