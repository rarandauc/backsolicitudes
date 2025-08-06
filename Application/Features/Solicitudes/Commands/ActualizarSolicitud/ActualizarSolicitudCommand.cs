using Application.Common.Dtos;
using Application.Common.Models;
using Domain.Enums;
using MediatR;

namespace Application.Features.Solicitudes.Commands.ActualizarSolicitud;
public record ActualizarSolicitudCommand(
    long Id,
    string Titulo,
    string? Descripcion,
    string DatosEspecificos,
    PrioridadSolicitud Prioridad) : IRequest<Result<SolicitudDto>>;
