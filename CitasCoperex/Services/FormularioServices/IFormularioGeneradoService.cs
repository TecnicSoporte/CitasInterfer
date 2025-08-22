using CitasCoperex.DTOs.FormulariosDTO;

namespace CitasCoperex.Services.FormularioServices
{
    public interface IFormularioGeneradoService
    {
        Task<FormularioGeneradoReadDto> CrearFormularioAsync(FormularioGeneradoCreateDto formularioDto);
        Task<FormularioGeneradoByTokenDto?> ObtenerPorTokenAsync(Guid token);
    }
}
