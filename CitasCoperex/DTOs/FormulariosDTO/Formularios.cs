using CitasCoperex.DTOs.CitaDTOs;
using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.FormulariosDTO
{
    // DTO para crear formulario
    public class FormularioGeneradoCreateDto
    {
        [Required(ErrorMessage = "El ID de la cita es requerido")]
        public int IdCita { get; set; }
        public DateTime? FechaExpiracion { get; set; }
    }

    // DTO de lectura
    public class FormularioGeneradoReadDto
    {
        public int Id { get; set; }
        public int IdCita { get; set; }
        public Guid Token { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaExpiracion { get; set; }

        // Propiedad de navegación
        public CitaReadDto? Cita { get; set; }
    }

    // DTO de lectura simple (sin propiedades de navegación)
    public class FormularioGeneradoSimpleReadDto
    {
        public int Id { get; set; }
        public int IdCita { get; set; }
        public Guid Token { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaExpiracion { get; set; }
    }

    // DTO para búsqueda por token
    public class FormularioGeneradoByTokenDto
    {
        public Guid Token { get; set; }
        public bool EsValido { get; set; }
        public CitaReadDto? Cita { get; set; }
    }
}
