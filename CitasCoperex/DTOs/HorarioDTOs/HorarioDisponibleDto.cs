namespace CitasCoperex.DTOs.HorarioDTOs
{
    public class HorarioDisponibleDto
    {
        public int IdHorario { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public int VentanillasDisponibles { get; set; }
        public List<int> VentanillasLibres { get; set; } = new List<int>();
    }
}
