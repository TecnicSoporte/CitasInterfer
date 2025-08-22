using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.HorarioVentanillaDTOs
{
    public class HorarioVentanillaCreateDto
    {
        [Required(ErrorMessage = "El ID del horario es requerido")]
        public int IdHorario { get; set; }

        [Required(ErrorMessage = "El ID de la ventanilla es requerido")]
        public int IdVentanilla { get; set; }

        public bool? Estado { get; set; } = true;
    }
}
