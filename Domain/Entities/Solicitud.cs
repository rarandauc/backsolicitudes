using Domain.Common;
using Domain.Enums;
using Domain.Events;
using Domain.VO;

namespace Domain.Entities;
public class Solicitud : BaseAuditableEntity<long>, IHasDomainEvents
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public string NumeroSolicitud { get; private set; } = string.Empty;
    public int TipoSolicitudId { get; private set; }
    public int UsuarioSolicitanteId { get; private set; }
    public int EstadoId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public DatosEspecificosSolicitud DatosEspecificos { get; private set; } = null!;
    public DateTime FechaSolicitud { get; private set; }
    public DateTime? FechaVencimiento { get; private set; }
    public DateTime? FechaRespuesta { get; private set; }
    public int? UsuarioAprobadorId { get; private set; }
    public string? ComentarioAprobador { get; private set; }
    public PrioridadSolicitud Prioridad { get; private set; } = PrioridadSolicitud.Media;

  
    public virtual TipoSolicitud TipoSolicitud { get; private set; } = null!;
    public virtual Usuario UsuarioSolicitante { get; private set; } = null!;
    public virtual EstadoSolicitudEntity Estado { get; private set; } = null!;
    public virtual Usuario? UsuarioAprobador { get; private set; }
    public virtual ICollection<SolicitudHistorial> Historial { get; private set; } = new List<SolicitudHistorial>();

  
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Solicitud() { } 

    public Solicitud(
        int tipoSolicitudId,
        int usuarioSolicitanteId,
        string titulo,
        DatosEspecificosSolicitud datosEspecificos,
        string? descripcion = null,
        PrioridadSolicitud prioridad = PrioridadSolicitud.Media,
        int usuarioCreacion = 0)
    {
        TipoSolicitudId = tipoSolicitudId;
        UsuarioSolicitanteId = usuarioSolicitanteId;
        EstadoId = 1; 
        Titulo = ValidarTitulo(titulo);
        Descripcion = descripcion;
        DatosEspecificos = datosEspecificos ?? throw new ArgumentNullException(nameof(datosEspecificos));
        FechaSolicitud = DateTime.UtcNow;
        Prioridad = prioridad;
        UsuarioCreacion = usuarioCreacion;

        
        NumeroSolicitud = $"SOL-{DateTime.UtcNow:yyyyMMddHHmmss}";

        AddDomainEvent(new SolicitudCreadaEvent(this));
    }

    public void ActualizarNumeroSolicitud()
    {
        NumeroSolicitud = $"SOL-{Id:00000000}";
    }

    public void ActualizarDatos(
        string titulo,
        string? descripcion,
        DatosEspecificosSolicitud datosEspecificos,
        PrioridadSolicitud prioridad,
        int usuarioModificacion)
    {
        if (EstadoId != 1) 
            throw new InvalidOperationException("Solo se pueden editar solicitudes en estado borrador");

        Titulo = ValidarTitulo(titulo);
        Descripcion = descripcion;
        DatosEspecificos = datosEspecificos ?? throw new ArgumentNullException(nameof(datosEspecificos));
        Prioridad = prioridad;
        UsuarioModificacion = usuarioModificacion;
        FechaModificacion = DateTime.UtcNow;

        AddDomainEvent(new SolicitudActualizadaEvent(this));
    }

    public void Enviar(int usuarioModificacion)
    {
        if (EstadoId != (int)EstadoSolicitud.Borrador) 
            throw new InvalidOperationException("Solo se pueden enviar solicitudes en estado borrador");

        EstadoId = (int)EstadoSolicitud.Pendiente; 
        UsuarioModificacion = usuarioModificacion;
        FechaModificacion = DateTime.UtcNow;

        AddDomainEvent(new SolicitudEnviadaEvent(this));
    }

    public void Aprobar(int usuarioAprobadorId, string? comentario = null)
    {
        if (EstadoId != (int)EstadoSolicitud.Pendiente)
            throw new InvalidOperationException("Solo se pueden aprobar solicitudes pendientes");

        EstadoId = (int)EstadoSolicitud.Aprobada; 
        UsuarioAprobadorId = usuarioAprobadorId;
        ComentarioAprobador = comentario;
        FechaRespuesta = DateTime.UtcNow;
        UsuarioModificacion = usuarioAprobadorId;
        FechaModificacion = DateTime.UtcNow;

        AddDomainEvent(new SolicitudAprobadaEvent(this));
    }

    public void Rechazar(int usuarioAprobadorId, string comentario)
    {
        if (EstadoId != (int)EstadoSolicitud.Pendiente) 
            throw new InvalidOperationException("Solo se pueden rechazar solicitudes pendientes");

        if (string.IsNullOrWhiteSpace(comentario))
            throw new ArgumentException("El comentario es requerido para rechazar una solicitud", nameof(comentario));

        EstadoId = (int)EstadoSolicitud.Rechazada;
        UsuarioAprobadorId = usuarioAprobadorId;
        ComentarioAprobador = comentario;
        FechaRespuesta = DateTime.UtcNow;
        UsuarioModificacion = usuarioAprobadorId;
        FechaModificacion = DateTime.UtcNow;

        AddDomainEvent(new SolicitudRechazadaEvent(this));
    }

    public void Cancelar(int usuarioModificacion, string? motivo = null)
    {
        if (EstadoId == (int)EstadoSolicitud.Rechazada || EstadoId == (int)EstadoSolicitud.Aprobada)
            throw new InvalidOperationException("No se pueden cancelar solicitudes aprobadas o rechazadas");

        EstadoId = (int)EstadoSolicitud.Cancelada;
        ComentarioAprobador = motivo;
        UsuarioModificacion = usuarioModificacion;
        FechaModificacion = DateTime.UtcNow;

        AddDomainEvent(new SolicitudCanceladaEvent(this));
    }

    public bool EstaVencida()
    {
        return FechaVencimiento.HasValue && DateTime.UtcNow > FechaVencimiento.Value && EstadoId == (int)EstadoSolicitud.Pendiente;
    }

    public int DiasTranscurridos()
    {
        var fechaReferencia = FechaRespuesta ?? DateTime.UtcNow;
        return (int)(fechaReferencia - FechaSolicitud).TotalDays;
    }

    private static string ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título no puede estar vacío", nameof(titulo));

        if (titulo.Length > 200)
            throw new ArgumentException("El título no puede exceder 200 caracteres", nameof(titulo));

        return titulo.Trim();
    }

    public void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void RemoveDomainEvent(IDomainEvent domainEvent) => _domainEvents.Remove(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
