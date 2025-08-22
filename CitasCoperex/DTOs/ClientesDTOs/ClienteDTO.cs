using CitasCoperex.Utilidades;
using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.ClientesDTOs
{
    public class ClienteCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        [MaxLength(8, ErrorMessage = "El número de teléfono no puede exceder los 8 caracteres")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "El CUI es obligatorio")]
        [CuiSinGuiones]
        public string? Cui { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public bool Estado { get; set; } = true;
    }

    public class ClienteReadDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Cui { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
    }

    public class ClienteUpdateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "El CUI es obligatorio")]
        [CuiSinGuiones]
        public string? Cui { get; set; }
        public bool Estado { get; set; }
    }
}
