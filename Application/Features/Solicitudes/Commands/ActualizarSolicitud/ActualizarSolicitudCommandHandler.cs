using Application.Common.Dtos;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Services;
using Application.Common.Models;
using AutoMapper;
using Domain.VO;
using MediatR;

namespace Application.Features.Solicitudes.Commands.ActualizarSolicitud;

public class ActualizarSolicitudCommandHandler : IRequestHandler<ActualizarSolicitudCommand, Result<SolicitudDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public ActualizarSolicitudCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Result<SolicitudDto>> Handle(ActualizarSolicitudCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
                return Result<SolicitudDto>.Failure("Usuario no autenticado");

            var usuarioId = _currentUserService.UserId.Value;

            var solicitud = await _unitOfWork.Solicitudes.GetByIdAsync(request.Id, cancellationToken);
            if (solicitud == null || !solicitud.Activo)
                return Result<SolicitudDto>.Failure("La solicitud no existe");
                        
            if (solicitud.UsuarioSolicitanteId != usuarioId)
                return Result<SolicitudDto>.Failure("No tiene permisos para editar esta solicitud");

            var datosEspecificos = DatosEspecificosSolicitud.Create(request.DatosEspecificos);

            solicitud.ActualizarDatos(
                request.Titulo,
                request.Descripcion,
                datosEspecificos,
                request.Prioridad,
                usuarioId);

            _unitOfWork.Solicitudes.Update(solicitud);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var solicitudDto = _mapper.Map<SolicitudDto>(solicitud);
            return Result<SolicitudDto>.Success(solicitudDto);
        }
        catch (InvalidOperationException ex)
        {
            return Result<SolicitudDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result<SolicitudDto>.Failure($"Error al actualizar la solicitud: {ex.Message}");
        }
    }
}
