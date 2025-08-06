namespace Application.Common.Dtos;


public record UsuarioDto(
    int Id,
    string NombreUsuario,
    string Email,
    string Nombre,
    string Apellido,
    string? Departamento,
    string? Cargo,
    int? JefeInmediatoId,
    string? NombreJefe,
    bool Activo,
    DateTime FechaCreacion);

public record UsuarioSummaryDto(
    int Id,
    string NombreUsuario,
    string NombreCompleto,
    string Email,
    string? Departamento);
