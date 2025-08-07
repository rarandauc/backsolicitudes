using Domain.Common;

namespace Domain.Entities;
public class EstadoSolicitudEntity : BaseEntity<int>
{
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }

    public virtual ICollection<Solicitud> Solicitudes { get; private set; } = new List<Solicitud>();

    private EstadoSolicitudEntity() { } 

    public EstadoSolicitudEntity(
        string codigo,
        string nombre,
        string? descripcion = null)

    {
        Codigo = ValidarCodigo(codigo);
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;
    }

    public void ActualizarInformacion(string nombre, string? descripcion, string? color, int orden)
    {
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;       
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


}
