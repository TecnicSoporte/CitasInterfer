using CitasCoperex.DTOs.HorarioDTOs;

namespace CitasCoperex.Services.HorarioServices
{
    public interface IDisponibilidadHorarioService
    {
        Task<List<DateOnly>> GetFechasDisponiblesAsync();
        Task<List<HorarioDisponibleDto>> GetHorariosDisponiblesPorFechaAsync(DateOnly fecha);
        Task<bool> TieneVentanillasDisponiblesAsync(int idHorario);
    }
}
