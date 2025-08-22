namespace CitasCoperex.DTOs.HorarioDTOs
{
    public class HorarioSimpleReadDto
    {
        public int Id { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
    }
}
