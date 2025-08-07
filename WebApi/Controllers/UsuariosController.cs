using Application.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace webApi.Controllers;

[Authorize]
public class UsuariosController : BaseApiController
{
    /// <summary>
    /// Obtiene todos los usuarios activos
    /// </summary>
    /// <returns>Lista de usuarios</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UsuarioSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UsuarioSummaryDto>>> GetUsuarios()
    {
        // Implementar query para obtener usuarios
        return Ok(new List<UsuarioSummaryDto>());
    }

    /// <summary>
    /// Obtiene un usuario específico por ID
    /// </summary>
    /// <param name="id">ID del usuario</param>
    /// <returns>Detalles del usuario</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> GetUsuario(int id)
    {
        // Implementar query para obtener usuario por ID
        return NotFound();
    }

    /// <summary>
    /// Obtiene usuarios por departamento
    /// </summary>
    /// <param name="departamento">Nombre del departamento</param>
    /// <returns>Lista de usuarios del departamento</returns>
    [HttpGet("departamento/{departamento}")]
    [ProducesResponseType(typeof(IEnumerable<UsuarioSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UsuarioSummaryDto>>> GetUsuariosPorDepartamento(string departamento)
    {
        // Implementar query para obtener usuarios por departamento
        return Ok(new List<UsuarioSummaryDto>());
    }
}
