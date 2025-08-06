using Application.Common.Interfaces;
using Application.Common.Interfaces.Services;
using Application.Common.Models;
using MediatR;

namespace Application.Features.Solicitudes.Commands.AprobarSolicitud;
public class AprobarSolicitudCommandHandler : IRequestHandler<AprobarSolicitudCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailService;

    public AprobarSolicitudCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _emailService = emailService;
    }

    public async Task<Result> Handle(AprobarSolicitudCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
                return Result.Failure("Usuario no autenticado");

            var usuarioId = _currentUserService.UserId.Value;

            var solicitud = await _unitOfWork.Solicitudes.GetByIdAsync(request.SolicitudId, cancellationToken);
            if (solicitud == null || !solicitud.Activo)
                return Result.Failure("La solicitud no existe");

            solicitud.Aprobar(usuarioId, request.Comentario);

            _unitOfWork.Solicitudes.Update(solicitud);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Por sis e requiere niotificar al solicitante
            try
            {
                await _emailService.EnviarEmailAsync(
                    solicitud.UsuarioSolicitante.Email,
                    $"Solicitud Aprobada - {solicitud.NumeroSolicitud}",
                    $"Su solicitud '{solicitud.Titulo}' ha sido aprobada.",
                    cancellationToken);
            }
            catch
            {
                // Log error pero no fallar la operación
            }

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error al aprobar la solicitud: {ex.Message}");
        }
    }
}
