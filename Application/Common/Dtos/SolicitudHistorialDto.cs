using Domain.Enums;

namespace Application.Common.Dtos;

public record SolicitudHistorialDto(
    long Id,
    long SolicitudId,
    string? EstadoAnterior,
    string EstadoNuevo,
    UsuarioSummaryDto Usuario,
    string? Comentario,
    DateTime FechaAccion,
    TipoAccionAuditoria TipoAccion);
