using Application.Common.Dtos;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        
        CreateMap<Usuario, UsuarioDto>()
            .ForMember(dest => dest.NombreJefe, opt => opt.MapFrom(src => src.JefeInmediato != null ? src.JefeInmediato.NombreCompleto : null));
        CreateMap<Usuario, UsuarioSummaryDto>()
            .ForMember(dest => dest.NombreCompleto, opt => opt.MapFrom(src => src.NombreCompleto));        
        CreateMap<TipoSolicitud, TipoSolicitudDto>();        
        CreateMap<EstadoSolicitudEntity, EstadoSolicitudDto>();       
        CreateMap<Solicitud, SolicitudDto>()
            .ForMember(dest => dest.DatosEspecificos, opt => opt.MapFrom(src => src.DatosEspecificos.JsonValue))
            .ForMember(dest => dest.DiasTranscurridos, opt => opt.MapFrom(src => src.DiasTranscurridos()))
            .ForMember(dest => dest.EstaVencida, opt => opt.MapFrom(src => src.EstaVencida()));
        CreateMap<Solicitud, SolicitudSummaryDto>()
            .ForMember(dest => dest.TipoSolicitud, opt => opt.MapFrom(src => src.TipoSolicitud.Nombre))
            .ForMember(dest => dest.UsuarioSolicitante, opt => opt.MapFrom(src => src.UsuarioSolicitante.NombreCompleto))
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.Nombre));       
        CreateMap<SolicitudHistorial, SolicitudHistorialDto>()
            .ForMember(dest => dest.EstadoAnterior, opt => opt.MapFrom(src => src.EstadoAnterior != null ? src.EstadoAnterior.Nombre : null))
            .ForMember(dest => dest.EstadoNuevo, opt => opt.MapFrom(src => src.EstadoNuevo.Nombre));
    }
}
