using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.VendedorDTOs
{
    public class VendedorCreateDto
    {
        [Required(ErrorMessage = "El primer nombre es obligatorio")]
        public string PrimerNombre { get; set; } = string.Empty;

        public string? SegundoNombre { get; set; }

        [Required(ErrorMessage = "El primer apellido es obligatorio")]
        public string PrimerApellido { get; set; } = string.Empty;

        public string? SegundoApellido { get; set; }

        [Required(ErrorMessage = "El tercer nombre es obligatorio")]
        public string TercerNombre { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        public string? Telefono { get; set; }
    }

    public class VendedorReadDto
    {
        public int Id { get; set; }
        public string PrimerNombre { get; set; } = string.Empty;
        public string? SegundoNombre { get; set; }
        public string PrimerApellido { get; set; } = string.Empty;
        public string? SegundoApellido { get; set; }
        public string TercerNombre { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefono { get; set; }

        // Propiedad calculada para nombre completo
        public string NombreCompleto =>
            $"{PrimerNombre} {SegundoNombre} {TercerNombre} {PrimerApellido} {SegundoApellido}".Trim().Replace("  ", " ");
    }

    public class VendedorUpdateDto
    {
        [Required(ErrorMessage = "El primer nombre es obligatorio")]
        public string PrimerNombre { get; set; } = string.Empty;

        public string? SegundoNombre { get; set; }

        [Required(ErrorMessage = "El primer apellido es obligatorio")]
        public string PrimerApellido { get; set; } = string.Empty;

        public string? SegundoApellido { get; set; }

        [Required(ErrorMessage = "El tercer nombre es obligatorio")]
        public string TercerNombre { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        public string? Telefono { get; set; }
    }
}
