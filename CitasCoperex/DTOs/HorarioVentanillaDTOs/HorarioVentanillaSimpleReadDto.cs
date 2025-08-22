namespace CitasCoperex.DTOs.HorarioVentanillaDTOs
{
    public class HorarioVentanillaSimpleReadDto
    {
        public int Id { get; set; }
        public int IdHorario { get; set; }
        public int IdVentanilla { get; set; }
        public bool? Estado { get; set; }
        public DateTime? FechaAsignacion { get; set; }
    }
}
