using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;
public class SolicitudHistorial : BaseEntity<long>
{
    public long SolicitudId { get; private set; }
    public int? EstadoAnteriorId { get; private set; }
    public int EstadoNuevoId { get; private set; }
    public int UsuarioId { get; private set; }
    public string? Comentario { get; private set; }
    public DateTime FechaAccion { get; private set; }
    public TipoAccionAuditoria TipoAccion { get; private set; }
    public string? DatosAnteriores { get; private set; }
    public string? DatosNuevos { get; private set; }
        
    public virtual Solicitud Solicitud { get; private set; } = null!;
    public virtual EstadoSolicitudEntity? EstadoAnterior { get; private set; }
    public virtual EstadoSolicitudEntity EstadoNuevo { get; private set; } = null!;
    public virtual Usuario Usuario { get; private set; } = null!;

    private SolicitudHistorial() { }

    public SolicitudHistorial(
        long solicitudId,
        int estadoNuevoId,
        int usuarioId,
        TipoAccionAuditoria tipoAccion,
        int? estadoAnteriorId = null,
        string? comentario = null,
        string? datosAnteriores = null,
        string? datosNuevos = null)
    {
        SolicitudId = solicitudId;
        EstadoAnteriorId = estadoAnteriorId;
        EstadoNuevoId = estadoNuevoId;
        UsuarioId = usuarioId;
        Comentario = comentario;
        FechaAccion = DateTime.UtcNow;
        TipoAccion = tipoAccion;
        DatosAnteriores = datosAnteriores;
        DatosNuevos = datosNuevos;
    }
}
