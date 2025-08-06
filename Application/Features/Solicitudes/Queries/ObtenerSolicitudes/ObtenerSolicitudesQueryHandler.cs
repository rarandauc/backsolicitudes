using Application.Common.Dtos;
using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using MediatR;

namespace Application.Features.Solicitudes.Queries.ObtenerSolicitudes;
public class ObtenerSolicitudesQueryHandler : IRequestHandler<ObtenerSolicitudesQuery, Result<PaginatedResult<SolicitudSummaryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObtenerSolicitudesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<SolicitudSummaryDto>>> Handle(ObtenerSolicitudesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var (items, totalCount) = await _unitOfWork.Solicitudes.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.UsuarioSolicitanteId,
                request.TipoSolicitudId,
                request.EstadoId,
                request.FechaInicio,
                request.FechaFin,
                request.Prioridad,
                request.SearchTerm,
                cancellationToken);

            var solicitudesDto = _mapper.Map<IEnumerable<SolicitudSummaryDto>>(items);

            var result = new PaginatedResult<SolicitudSummaryDto>(
                solicitudesDto,
                totalCount,
                request.PageNumber,
                request.PageSize);

            return Result<PaginatedResult<SolicitudSummaryDto>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<SolicitudSummaryDto>>.Failure($"Error al obtener las solicitudes: {ex.Message}");
        }
    }
}
