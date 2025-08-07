using Application.Common.Dtos;
using Application.Features.Solicitudes.Commands.ActualizarSolicitud;
using Application.Features.Solicitudes.Commands.AprobarSolicitud;
using Application.Features.Solicitudes.Commands.CrearSolicitud;
using Application.Features.Solicitudes.Queries.ObtenerSolicitudes;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace webApi.Controllers;
[Authorize]
public class SolicitudesController : BaseApiController
{


    public SolicitudesController() : base() { }

    public SolicitudesController(ISender mediator) : base(mediator) { }
    /// <summary>
    /// Obtiene una lista paginada de solicitudes con filtros opcionales
    /// </summary>
    /// <param name="pageNumber">Número de página (por defecto 1)</param>
    /// <param name="pageSize">Tamaño de página (por defecto 20)</param>
    /// <param name="usuarioSolicitanteId">ID del usuario solicitante</param>
    /// <param name="tipoSolicitudId">ID del tipo de solicitud</param>
    /// <param name="estadoId">ID del estado</param>
    /// <param name="fechaInicio">Fecha de inicio del filtro</param>
    /// <param name="fechaFin">Fecha de fin del filtro</param>
    /// <param name="prioridad">Prioridad de la solicitud</param>
    /// <param name="searchTerm">Término de búsqueda</param>
    /// <returns>Lista paginada de solicitudes</returns>
    [HttpGet]
    [ProducesResponseType(typeof(SolicitudSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetSolicitudes(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] int? usuarioSolicitanteId = null,
        [FromQuery] int? tipoSolicitudId = null,
        [FromQuery] int? estadoId = null,
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null,
        [FromQuery] PrioridadSolicitud? prioridad = null,
        [FromQuery] string? searchTerm = null)
    {
        var query = new ObtenerSolicitudesQuery(
            pageNumber, pageSize, usuarioSolicitanteId, tipoSolicitudId,
            estadoId, fechaInicio, fechaFin, prioridad, searchTerm);

        var result = await Mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene una solicitud específica por ID
    /// </summary>
    /// <param name="id">ID de la solicitud</param>
    /// <returns>Detalles de la solicitud</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SolicitudDto>> GetSolicitud(long id)
    {
        // Implementar query para obtener solicitud por ID
        // var query = new ObtenerSolicitudPorIdQuery(id);
        // var result = await Mediator.Send(query);
        // return HandleResult(result);

        return NotFound();
    }

    /// <summary>
    /// Crea una nueva solicitud
    /// </summary>
    /// <param name="command">Datos de la solicitud a crear</param>
    /// <returns>Solicitud creada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SolicitudDto>> CrearSolicitud([FromBody] CrearSolicitudCommand command)
    {
        var result = await Mediator.Send(command);

        if (result.IsSuccess)
        {
            return CreatedAtAction(
                nameof(GetSolicitud),
                new { id = result.Value!.Id },
                result.Value);
        }

        return HandleResult(result);
    }

    /// <summary>
    /// Actualiza una solicitud existente
    /// </summary>
    /// <param name="id">ID de la solicitud</param>
    /// <param name="command">Datos actualizados</param>
    /// <returns>Solicitud actualizada</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SolicitudDto>> ActualizarSolicitud(long id, [FromBody] ActualizarSolicitudCommand command)
    {
        if (id != command.Id)
            return BadRequest("El ID de la URL no coincide con el del cuerpo de la solicitud");

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Aprueba una solicitud
    /// </summary>
    /// <param name="id">ID de la solicitud</param>
    /// <param name="command">Datos de aprobación</param>
    /// <returns>Resultado de la operación</returns>
    [HttpPost("{id:long}/aprobar")]
    [Authorize(Policy = "RequireApproverRole")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> AprobarSolicitud(long id, [FromBody] AprobarSolicitudCommand command)
    {
        if (id != command.SolicitudId)
            return BadRequest("El ID de la URL no coincide con el del cuerpo de la solicitud");

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Rechaza una solicitud
    /// </summary>
    /// <param name="id">ID de la solicitud</param>
    /// <param name="comentario">Comentario del rechazo</param>
    /// <returns>Resultado de la operación</returns>
    [HttpPost("{id:long}/rechazar")]
    [Authorize(Policy = "RequireApproverRole")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> RechazarSolicitud(long id, [FromBody] string comentario)
    {
        // Implementar comando de rechazo
        // var command = new RechazarSolicitudCommand(id, comentario);
        // var result = await Mediator.Send(command);
        // return HandleResult(result);

        return Ok();
    }

    /// <summary>
    /// Cancela una solicitud
    /// </summary>
    /// <param name="id">ID de la solicitud</param>
    /// <param name="motivo">Motivo de la cancelación</param>
    /// <returns>Resultado de la operación</returns>
    [HttpPost("{id:long}/cancelar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CancelarSolicitud(long id, [FromBody] string? motivo = null)
    {
        // Implementar comando de cancelación
        // var command = new CancelarSolicitudCommand(id, motivo);
        // var result = await Mediator.Send(command);
        // return HandleResult(result);

        return Ok();
    }

    /// <summary>
    /// Obtiene el historial de una solicitud
    /// </summary>
    /// <param name="id">ID de la solicitud</param>
    /// <returns>Historial de la solicitud</returns>
    [HttpGet("{id:long}/historial")]
    [ProducesResponseType(typeof(IEnumerable<SolicitudHistorialDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<SolicitudHistorialDto>>> GetHistorialSolicitud(long id)
    {
        // Implementar query para obtener historial
        // var query = new ObtenerHistorialSolicitudQuery(id);
        // var result = await Mediator.Send(query);
        // return HandleResult(result);

        return Ok(new List<SolicitudHistorialDto>());
    }
}

