using CitasCoperex.DTOs.ClientesDTOs;
using CitasCoperex.DTOs.HorarioVentanillaDTOs;
using CitasCoperex.Utilidades;
using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.CitaDTOs
{
    // DTO para crear cita con datos de cliente existente
    public class CitaCreateDto
    {
        [Required(ErrorMessage = "El ID del horario ventanilla es requerido")]
        public int IdHorarioVentanilla { get; set; }

        [Required(ErrorMessage = "El ID del cliente es requerido")]
        public int IdCliente { get; set; }
        public string? Observaciones { get; set; }
    }

    // DTO para crear cita completa (cliente nuevo + cita)
    public class CitaCompletaCreateDto
    {
        public int IdHorario { get; set; }
        // Datos del cliente
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreCliente { get; set; } = string.Empty;
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El teléfono debe contener 8 dígitos")]
        [Required(ErrorMessage = "El número de teléfono es requerido")]
        public string? TelefonoCliente { get; set; }
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? EmailCliente { get; set; }

        [Required(ErrorMessage = "La confirmación del email es obligatoria")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        [Compare(nameof(EmailCliente), ErrorMessage = "Los correos electrónicos no coinciden")]
        [Display(Name = "Confirmar Email")]
        public string ConfirmarEmailCliente { get; set; } = string.Empty;

        [CuiSinGuiones]
        [Required(ErrorMessage = "El CUI es requerido")]
        public string? Cui { get; set; }
        // Datos de la cita
        public string? Observaciones { get; set; }
    }

    // DTO de lectura completo
    public class CitaReadDto
    {
        public int Id { get; set; }
        public int IdHorarioVentanilla { get; set; }
        public int IdCliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Estado { get; set; }
        public string? Observaciones { get; set; }

        // Propiedades de navegación
        public HorarioVentanillaReadDto? HorarioVentanilla { get; set; }
        public ClienteReadDto? Cliente { get; set; }
    }

    // DTO de lectura simple (sin propiedades de navegación)
    public class CitaSimpleReadDto
    {
        public int Id { get; set; }
        public int IdHorarioVentanilla { get; set; }
        public int IdCliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Estado { get; set; }
        public string? Observaciones { get; set; }
    }

    // DTO para actualización
    public class CitaUpdateDto
    {
        public bool Estado { get; set; }
        public string? Observaciones { get; set; }
    }

    // DTO para vista con información combinada (retrocompatibilidad)
    public class CitaConClienteDto
    {
        public int Id { get; set; }
        public int IdHorarioVentanilla { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string? TelefonoCliente { get; set; }
        public string? EmailCliente { get; set; }
        public string? Cui { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Estado { get; set; }
        public string? Observaciones { get; set; }
        public HorarioVentanillaReadDto? HorarioVentanilla { get; set; }
    }
}
