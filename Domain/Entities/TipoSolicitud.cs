using Domain.Common;

namespace Domain.Entities;
public class TipoSolicitud : BaseAuditableEntity<int>
{
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public string? JsonSchema { get; private set; }
    public bool RequiereAprobacion { get; private set; } = true;
    public int DiasMaximosRespuesta { get; private set; } = 5;

    // Navigation Properties
    public virtual ICollection<Solicitud> Solicitudes { get; private set; } = new List<Solicitud>();

    private TipoSolicitud() { } // Para EF Core

    public TipoSolicitud(
        string codigo,
        string nombre,
        string? descripcion = null,
        string? jsonSchema = null,
        bool requiereAprobacion = true,
        int diasMaximosRespuesta = 5,
        int usuarioCreacion = 0)
    {
        Codigo = ValidarCodigo(codigo);
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;
        JsonSchema = ValidarJsonSchema(jsonSchema);
        RequiereAprobacion = requiereAprobacion;
        DiasMaximosRespuesta = ValidarDiasMaximos(diasMaximosRespuesta);
        UsuarioCreacion = usuarioCreacion;
    }

    public void ActualizarInformacion(
        string nombre,
        string? descripcion,
        string? jsonSchema,
        bool requiereAprobacion,
        int diasMaximosRespuesta,
        int usuarioModificacion)
    {
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;
        JsonSchema = ValidarJsonSchema(jsonSchema);
        RequiereAprobacion = requiereAprobacion;
        DiasMaximosRespuesta = ValidarDiasMaximos(diasMaximosRespuesta);
        UsuarioModificacion = usuarioModificacion;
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

        if (nombre.Length > 100)
            throw new ArgumentException("El nombre no puede exceder 100 caracteres", nameof(nombre));

        return nombre.Trim();
    }

    private static string? ValidarJsonSchema(string? jsonSchema)
    {
        if (jsonSchema is null) return null;

        try
        {
            System.Text.Json.JsonDocument.Parse(jsonSchema);
        }
        catch (System.Text.Json.JsonException)
        {
            throw new ArgumentException("El esquema JSON no es válido", nameof(jsonSchema));
        }

        return jsonSchema;
    }

    private static int ValidarDiasMaximos(int dias)
    {
        if (dias <= 0)
            throw new ArgumentException("Los días máximos de respuesta deben ser mayor a 0", nameof(dias));

        if (dias > 365)
            throw new ArgumentException("Los días máximos de respuesta no pueden exceder 365", nameof(dias));

        return dias;
    }
}
