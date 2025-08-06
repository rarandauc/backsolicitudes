using Application.Common.Dtos;
using Application.Common.Models;
using Domain.Enums;
using MediatR;

namespace Application.Features.Solicitudes.Queries.ObtenerSolicitudes;
public record ObtenerSolicitudesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    int? UsuarioSolicitanteId = null,
    int? TipoSolicitudId = null,
    int? EstadoId = null,
    DateTime? FechaInicio = null,
    DateTime? FechaFin = null,
    PrioridadSolicitud? Prioridad = null,
    string? SearchTerm = null) : IRequest<Result<PaginatedResult<SolicitudSummaryDto>>>;
