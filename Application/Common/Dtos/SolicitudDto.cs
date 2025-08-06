using Domain.Enums;

namespace Application.Common.Dtos;
public record SolicitudDto(
    long Id,
    string NumeroSolicitud,
    TipoSolicitudDto TipoSolicitud,
    UsuarioSummaryDto UsuarioSolicitante,
    EstadoSolicitudDto Estado,
    string Titulo,
    string? Descripcion,
    string DatosEspecificos,
    DateTime FechaSolicitud,
    DateTime? FechaVencimiento,
    DateTime? FechaRespuesta,
    UsuarioSummaryDto? UsuarioAprobador,
    string? ComentarioAprobador,
    PrioridadSolicitud Prioridad,
    int DiasTranscurridos,
    bool EstaVencida);

public record SolicitudSummaryDto(
    long Id,
    string NumeroSolicitud,
    string TipoSolicitud,
    string UsuarioSolicitante,
    string Estado,
    string Titulo,
    DateTime FechaSolicitud,
    PrioridadSolicitud Prioridad);