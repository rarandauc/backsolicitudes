using Application.Common.Dtos;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Services;
using Application.Common.Models;
using AutoMapper;
using Domain.Entities;
using Domain.VO;
using MediatR;

namespace Application.Features.Solicitudes.Commands.CrearSolicitud;
public class CrearSolicitudCommandHandler : IRequestHandler<CrearSolicitudCommand, Result<SolicitudDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public CrearSolicitudCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Result<SolicitudDto>> Handle(CrearSolicitudCommand request, CancellationToken cancellationToken)
    {
        try
        {            
            if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
                return Result<SolicitudDto>.Failure("Usuario no autenticado");

            var usuarioId = _currentUserService.UserId.Value;
         
            var tipoSolicitud = await _unitOfWork.TiposSolicitud.GetByIdAsync(request.TipoSolicitudId, cancellationToken);
            if (tipoSolicitud == null || !tipoSolicitud.Activo)
                return Result<SolicitudDto>.Failure("El tipo de solicitud no existe o no está activo");
                        
            var datosEspecificos = DatosEspecificosSolicitud.Create(request.DatosEspecificos);
                        
            var solicitud = new Solicitud(
                request.TipoSolicitudId,
                usuarioId,
                request.Titulo,
                datosEspecificos,
                request.Descripcion,
                request.Prioridad,
                usuarioId);
            
            await _unitOfWork.Solicitudes.AddAsync(solicitud, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
                        
            solicitud.ActualizarNumeroSolicitud();
            _unitOfWork.Solicitudes.Update(solicitud);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
                        
            var solicitudCompleta = await _unitOfWork.Solicitudes.GetByIdAsync(solicitud.Id, cancellationToken);
            var solicitudDto = _mapper.Map<SolicitudDto>(solicitudCompleta);

            return Result<SolicitudDto>.Success(solicitudDto);
        }
        catch (Exception ex)
        {
            return Result<SolicitudDto>.Failure($"Error al crear la solicitud: {ex.Message}");
        }
    }
}
