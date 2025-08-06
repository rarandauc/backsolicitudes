using Application.Common.Models;
using MediatR;

namespace Application.Features.Solicitudes.Commands.AprobarSolicitud;
public record AprobarSolicitudCommand(
    long SolicitudId,
    string? Comentario = null) : IRequest<Result>;
