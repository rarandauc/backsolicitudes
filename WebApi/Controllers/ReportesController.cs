using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace webApi.Controllers;

[Authorize]
public class ReportesController : BaseApiController
{
    /// <summary>
    /// Genera reporte general de solicitudes
    /// </summary>
    /// <param name="fechaInicio">Fecha de inicio</param>
    /// <param name="fechaFin">Fecha de fin</param>
    /// <returns>Datos del reporte</returns>
    [HttpGet("general")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetReporteGeneral(
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        // Implementar query para reporte general
        return Ok(new { message = "Reporte general" });
    }

    /// <summary>
    /// Genera reporte por departamento
    /// </summary>
    /// <param name="fechaInicio">Fecha de inicio</param>
    /// <param name="fechaFin">Fecha de fin</param>
    /// <returns>Datos del reporte por departamento</returns>
    [HttpGet("departamentos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetReportePorDepartamento(
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        // Implementar query para reporte por departamento
        return Ok(new { message = "Reporte por departamento" });
    }

    /// <summary>
    /// Genera reporte por tipo de solicitud
    /// </summary>
    /// <param name="fechaInicio">Fecha de inicio</param>
    /// <param name="fechaFin">Fecha de fin</param>
    /// <returns>Datos del reporte por tipo</returns>
    [HttpGet("tipos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetReportePorTipo(
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        // Implementar query para reporte por tipo
        return Ok(new { message = "Reporte por tipo de solicitud" });
    }
}