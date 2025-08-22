using CitasCoperex.DTOs.HorarioVentanillaDTOs;

namespace CitasCoperex.DTOs.HorarioDTOs
{
    public class HorarioReadDto
    {
        public int Id { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public List<HorarioVentanillaReadDto> HorarioVentanillas { get; set; } = new List<HorarioVentanillaReadDto>();
    }
}
