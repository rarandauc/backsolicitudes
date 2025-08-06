using Application.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace webApi.Controllers;

[Authorize]
public class TiposSolicitudController : BaseApiController
{
    /// <summary>
    /// Obtiene todos los tipos de solicitud activos
    /// </summary>
    /// <returns>Lista de tipos de solicitud</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TipoSolicitudDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TipoSolicitudDto>>> GetTiposSolicitud()
    {
        // Implementar query para obtener tipos de solicitud
        return Ok(new List<TipoSolicitudDto>());
    }

    /// <summary>
    /// Obtiene un tipo de solicitud específico por ID
    /// </summary>
    /// <param name="id">ID del tipo de solicitud</param>
    /// <returns>Detalles del tipo de solicitud</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TipoSolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TipoSolicitudDto>> GetTipoSolicitud(int id)
    {
        // Implementar query para obtener tipo de solicitud por ID
        return NotFound();
    }

    /// <summary>
    /// Crea un nuevo tipo de solicitud
    /// </summary>
    /// <param name="command">Datos del tipo de solicitud</param>
    /// <returns>Tipo de solicitud creado</returns>
    [HttpPost]
    [Authorize(Policy = "RequireAdministratorRole")]
    [ProducesResponseType(typeof(TipoSolicitudDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TipoSolicitudDto>> CrearTipoSolicitud([FromBody] object command)
    {
        // Implementar comando para crear tipo de solicitud
        return CreatedAtAction(nameof(GetTipoSolicitud), new { id = 1 }, new { });
    }
}
