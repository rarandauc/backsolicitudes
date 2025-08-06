using Application.Common.Dtos;
using Application.Common.Models;
using Domain.Enums;
using MediatR;


namespace Application.Features.Solicitudes.Commands.CrearSolicitud;
public record CrearSolicitudCommand(
    int TipoSolicitudId,
    string Titulo,
    string? Descripcion,
    string DatosEspecificos,
    PrioridadSolicitud Prioridad = PrioridadSolicitud.Media) : IRequest<Result<SolicitudDto>>;

