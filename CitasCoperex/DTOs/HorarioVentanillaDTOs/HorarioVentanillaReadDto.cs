using CitasCoperex.DTOs.CitaDTOs;
using CitasCoperex.DTOs.HorarioDTOs;
using CitasCoperex.DTOs.VentanillaDTOs;

namespace CitasCoperex.DTOs.HorarioVentanillaDTOs
{
    public class HorarioVentanillaReadDto
    {
        public int Id { get; set; }
        public int IdHorario { get; set; }
        public int IdVentanilla { get; set; }
        public bool? Estado { get; set; }
        public DateTime? FechaAsignacion { get; set; }
        public HorarioSimpleReadDto? Horario { get; set; }
        public VentanillaSimpleReadDto? Ventanilla { get; set; }
        public List<CitaReadDto> Citas { get; set; } = new List<CitaReadDto>();

    }
}