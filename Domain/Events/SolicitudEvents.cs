using Domain.Common;
using Domain.Entities;

namespace Domain.Events;

public sealed class SolicitudCreadaEvent : DomainEvent
{
    public Solicitud Solicitud { get; }

    public SolicitudCreadaEvent(Solicitud solicitud)
    {
        Solicitud = solicitud;
    }
}

public sealed class SolicitudActualizadaEvent : DomainEvent
{
    public Solicitud Solicitud { get; }

    public SolicitudActualizadaEvent(Solicitud solicitud)
    {
        Solicitud = solicitud;
    }
}

public sealed class SolicitudEnviadaEvent : DomainEvent
{
    public Solicitud Solicitud { get; }

    public SolicitudEnviadaEvent(Solicitud solicitud)
    {
        Solicitud = solicitud;
    }
}

public sealed class SolicitudAprobadaEvent : DomainEvent
{
    public Solicitud Solicitud { get; }

    public SolicitudAprobadaEvent(Solicitud solicitud)
    {
        Solicitud = solicitud;
    }
}

public sealed class SolicitudRechazadaEvent : DomainEvent
{
    public Solicitud Solicitud { get; }

    public SolicitudRechazadaEvent(Solicitud solicitud)
    {
        Solicitud = solicitud;
    }
}

public sealed class SolicitudCanceladaEvent : DomainEvent
{
    public Solicitud Solicitud { get; }

    public SolicitudCanceladaEvent(Solicitud solicitud)
    {
        Solicitud = solicitud;
    }
}
