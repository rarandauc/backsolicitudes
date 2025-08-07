
using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Solicitudes.Commands.ActualizarSolicitud;
using Application.Features.Solicitudes.Commands.AprobarSolicitud;
using Application.Features.Solicitudes.Commands.CrearSolicitud;
using Application.Features.Solicitudes.Queries.ObtenerSolicitudes;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using webApi.Controllers;

namespace WebApp.Testing;

public class SolicitudesControllerTests
{
    private Mock<IMediator> _mediatorMock;
    private SolicitudesController _controller;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new SolicitudesController(_mediatorMock.Object);
    }

    [Test]
    public async Task GetSolicitudes_ReturnsOkResult()
    {
        var solicitudes = new List<SolicitudSummaryDto>
    {
        new(1, "Solicitud 1", "Descripción 1", "Pendiente", "Acceso", "Rodrigo Aranda", DateTime.UtcNow, PrioridadSolicitud.Alta),
    };

        var paginatedResult = new PaginatedResult<SolicitudSummaryDto>(
            solicitudes, totalCount: 2, pageSize: 10, pageNumber: 1
        );

        var result = Result<PaginatedResult<SolicitudSummaryDto>>.Success(paginatedResult);
        _mediatorMock.Setup(m => m.Send(It.IsAny<ObtenerSolicitudesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);        
        var actionResult = await _controller.GetSolicitudes();       
        Assert.That(actionResult, Is.TypeOf<OkObjectResult>());
        var okResult = actionResult as OkObjectResult;
        Assert.That(okResult!.Value, Is.TypeOf<PaginatedResult<SolicitudSummaryDto>>());
    }

    [Test]
    public async Task GetSolicitud_ReturnsNotFound()
    {
        long solicitudId = 1;


        var result = await _controller.GetSolicitud(solicitudId);


        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }


    [Test]
    public async Task CrearSolicitud_ReturnsCreatedAtAction()
    {
        var command = new CrearSolicitudCommand(
            TipoSolicitudId: 1,
            Titulo: "Solicitud de acceso",
            Descripcion: "Necesito acceso al sistema",
            DatosEspecificos: "{}",
            Prioridad: PrioridadSolicitud.Alta
        );


        var solicitudDto = new SolicitudDto(
            Id: 1,
            NumeroSolicitud: "SOL-0001",
            TipoSolicitud: new TipoSolicitudDto(
                Id: 101,
                Codigo: "ACCESO_SISTEMAS",
                Nombre: "Acceso a sistemas",
                Descripcion: "Solicitud para acceso a sistemas internos",
                JsonSchema: "{}",
                RequiereAprobacion: true,
                DiasMaximosRespuesta: 5,
                Activo: true
            ),
            UsuarioSolicitante: new UsuarioSummaryDto(
                Id: 2001,
                NombreUsuario: "juan.perez",
                NombreCompleto: "Juan Pérez",
                Email: "",
                Departamento: "IT"
            ),
            Estado: new EstadoSolicitudDto(
                Id: 1,
                Codigo: "PENDIENTE",
                Nombre: "Pendiente",
                Descripcion: "Solicitud pendiente de aprobación"
            ),
            Titulo: "Acceso a SAP",
            Descripcion: "Necesito acceso al sistema SAP",
            DatosEspecificos: "{ \"sistema\": \"SAP\" }",
            FechaSolicitud: DateTime.UtcNow,
            FechaVencimiento: DateTime.UtcNow.AddDays(5),
            FechaRespuesta: null,
            UsuarioAprobador: new UsuarioSummaryDto(
                Id: 2002,
                NombreUsuario: "rodrigo.aranda",
                NombreCompleto: "Rodrigo Aranda Fernandez",
                Email: "rodrigoarandaf@gmail.com",
                Departamento: "IT"
            ),
            ComentarioAprobador: null,
            Prioridad: PrioridadSolicitud.Alta,
            DiasTranscurridos: 2,
            EstaVencida: false
        );


        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SolicitudDto>.Success(solicitudDto));

        var result = await _controller.CrearSolicitud(command);

        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.That(createdResult!.Value, Is.EqualTo(solicitudDto));
    }


    [Test]
    public async Task ActualizarSolicitud_ReturnsBadRequest_WhenIdMismatch()
    {
        var command = new ActualizarSolicitudCommand(
            Id: 2,
            Titulo:"Pruebas",
            Descripcion: "Actualización de solicitud",
            DatosEspecificos: "{}",
            Prioridad: PrioridadSolicitud.Media
            );

        long id = 1;        
        var result = await _controller.ActualizarSolicitud(id, command);        
        Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task AprobarSolicitud_ReturnsBadRequest_WhenIdMismatch()
    {

        var command = new AprobarSolicitudCommand(
            SolicitudId: 2
            );
            
        long id = 1;
        var result = await _controller.AprobarSolicitud(id, command);
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task RechazarSolicitud_ReturnsOk()
    {       
        var result = await _controller.RechazarSolicitud(1, "Motivo de rechazo");
        Assert.That(result, Is.TypeOf<OkResult>());
    }

    [Test]
    public async Task CancelarSolicitud_ReturnsOk()  {
       
        var result = await _controller.CancelarSolicitud(1, "Motivo de cancelación");
        Assert.That(result, Is.TypeOf<OkResult>());
    }

    [Test]
    public async Task GetHistorialSolicitud_ReturnsOk()
    {      
        var result = await _controller.GetHistorialSolicitud(1);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult.Value, Is.TypeOf<List<SolicitudHistorialDto>>());
    }
}

