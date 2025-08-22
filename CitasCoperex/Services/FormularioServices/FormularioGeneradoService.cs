using AutoMapper;
using CitasCoperex.DTOs.FormulariosDTO;
using CitasCoperex.Models;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Services.FormularioServices
{
    public class FormularioGeneradoService : IFormularioGeneradoService
    {
        private readonly CitasCoperexContext _context;
        private readonly IMapper _mapper;

        public FormularioGeneradoService(CitasCoperexContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<FormularioGeneradoReadDto> CrearFormularioAsync(FormularioGeneradoCreateDto formularioDto)
        {
            var formulario = _mapper.Map<FormulariosGenerado>(formularioDto);
            _context.FormulariosGenerados.Add(formulario);
            await _context.SaveChangesAsync();

            // Se Crea el DTO manualmente para asegurar que incluya el token
            return new FormularioGeneradoReadDto
            {
                Id = formulario.Id,
                IdCita = formulario.IdCita,
                Token = formulario.Token,
                FechaCreacion = formulario.FechaCreacion,
                FechaExpiracion = formulario.FechaExpiracion
            };
        }

        public async Task<FormularioGeneradoByTokenDto?> ObtenerPorTokenAsync(Guid token)
        {
            var formulario = await _context.FormulariosGenerados
                .Include(f => f.IdCitaNavigation)
                    .ThenInclude(c => c.IdClienteNavigation)
                .Include(f => f.IdCitaNavigation)
                    .ThenInclude(c => c.IdHorarioVentanillaNavigation)
                        .ThenInclude(hv => hv.IdHorarioNavigation)
                .Include(f => f.IdCitaNavigation)
                    .ThenInclude(c => c.IdHorarioVentanillaNavigation)
                        .ThenInclude(hv => hv.IdVentanillaNavigation)
                .FirstOrDefaultAsync(f => f.Token == token);

            return formulario != null ? _mapper.Map<FormularioGeneradoByTokenDto>(formulario) : null;
        }
    }
}
