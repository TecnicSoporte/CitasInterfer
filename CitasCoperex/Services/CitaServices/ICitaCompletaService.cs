using CitasCoperex.DTOs.CitaDTOs;

namespace CitasCoperex.Services.CitaServices
{
    public interface ICitaCompletaService
    {
        Task<CitaReadDto> CrearCitaCompletaAsync(CitaCompletaCreateDto citaDto);
        Task<int> AsignarVentanillaAleatoria(int idHorario);
        Task<bool> PuedeCrearNuevaCitaAsync(string cui);
    }
}
