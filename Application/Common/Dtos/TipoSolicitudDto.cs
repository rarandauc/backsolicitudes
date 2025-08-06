namespace Application.Common.Dtos;

public record TipoSolicitudDto(
    int Id,
    string Codigo,
    string Nombre,
    string? Descripcion,
    string? JsonSchema,
    bool RequiereAprobacion,
    int DiasMaximosRespuesta,
    bool Activo);
