using Application.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace webApi.Controllers;

[Authorize]
public class EstadosController : BaseApiController
{
    /// <summary>
    /// Obtiene todos los estados de solicitud
    /// </summary>
    /// <returns>Lista de estados</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EstadoSolicitudDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EstadoSolicitudDto>>> GetEstados()
    {
        // Implementar query para obtener estados
        return Ok(new List<EstadoSolicitudDto>());
    }
}
