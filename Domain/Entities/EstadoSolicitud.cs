using Domain.Common;

namespace Domain.Entities;
public class EstadoSolicitudEntity : BaseEntity<int>
{
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public string? Color { get; private set; }
    public int Orden { get; private set; }

    public virtual ICollection<Solicitud> Solicitudes { get; private set; } = new List<Solicitud>();

    private EstadoSolicitudEntity() { } 

    public EstadoSolicitudEntity(
        string codigo,
        string nombre,
        string? descripcion = null,
        string? color = null,
        int orden = 0)
    {
        Codigo = ValidarCodigo(codigo);
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;
        Color = ValidarColor(color);
        Orden = orden;
    }

    public void ActualizarInformacion(string nombre, string? descripcion, string? color, int orden)
    {
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;
        Color = ValidarColor(color);
        Orden = orden;
        FechaModificacion = DateTime.UtcNow;
    }

    private static string ValidarCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código no puede estar vacío", nameof(codigo));

        if (codigo.Length > 20)
            throw new ArgumentException("El código no puede exceder 20 caracteres", nameof(codigo));

        return codigo.ToUpperInvariant().Trim();
    }

    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío", nameof(nombre));

        if (nombre.Length > 50)
            throw new ArgumentException("El nombre no puede exceder 50 caracteres", nameof(nombre));

        return nombre.Trim();
    }

    private static string? ValidarColor(string? color)
    {
        if (color is null) return null;

        if (!color.StartsWith('#') || color.Length != 7)
            throw new ArgumentException("El color debe tener formato hexadecimal (#RRGGBB)", nameof(color));

        return color.ToUpperInvariant();
    }
}
