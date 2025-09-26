using AutoMapper;
using CitasCoperex.DTOs.CitaDTOs;
using CitasCoperex.DTOs.ClientesDTOs;
using CitasCoperex.DTOs.FormulariosDTO;
using CitasCoperex.DTOs.HorarioDTOs;
using CitasCoperex.DTOs.HorarioVentanillaDTOs;
using CitasCoperex.DTOs.VentanillaDTOs;
using CitasCoperex.Models;

namespace CitasCoperex.Mapper
{
    public class VendedorReadDto : Profile
    {
        public VendedorReadDto()
        {
            // Mapeos para Cliente
            CreateMap<Cliente, ClienteReadDto>();
            CreateMap<ClienteCreateDto, Cliente>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // Mapeos para Vendedor
            CreateMap<Vendedor, DTOs.VendedorDTOs.VendedorReadDto>();

            // Mapeos para Ventanilla 
            CreateMap<Ventanilla, VentanillaSimpleReadDto>();

            // Mapeos para Horario
            CreateMap<Horario, HorarioSimpleReadDto>();

            // Mapeos para HorarioVentanilla
            CreateMap<HorarioVentanilla, HorarioVentanillaReadDto>()
                .ForMember(dest => dest.Horario, opt => opt.MapFrom(src => src.IdHorarioNavigation))
                .ForMember(dest => dest.Ventanilla, opt => opt.MapFrom(src => src.IdVentanillaNavigation));
            
            CreateMap<HorarioVentanillaCreateDto, HorarioVentanilla>()
                .ForMember(dest => dest.FechaAsignacion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado ?? true));

            // Mapeos para Cita
            CreateMap<Cita, CitaReadDto>()
                .ForMember(dest => dest.HorarioVentanilla, opt => opt.MapFrom(src => src.IdHorarioVentanillaNavigation))
                .ForMember(dest => dest.Cliente, opt => opt.MapFrom(src => src.IdClienteNavigation));

            CreateMap<CitaCreateDto, Cita>()
                .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => true));

            // Mapeos para FormularioGenerado
            CreateMap<FormulariosGenerado, FormularioGeneradoReadDto>()
                .ForMember(dest => dest.Cita, opt => opt.MapFrom(src => src.IdCitaNavigation));

            CreateMap<FormularioGeneradoCreateDto, FormulariosGenerado>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Token, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<FormulariosGenerado, FormularioGeneradoByTokenDto>()
                .ForMember(dest => dest.Token, opt => opt.MapFrom(src => src.Token))
                .ForMember(dest => dest.EsValido, opt => opt.MapFrom(src =>
                    src.FechaExpiracion == null || src.FechaExpiracion > DateTime.Now))
                .ForMember(dest => dest.Cita, opt => opt.MapFrom(src => src.IdCitaNavigation));

            CreateMap<FormulariosGenerado, FormularioGeneradoReadDto>();
        }
    }
}