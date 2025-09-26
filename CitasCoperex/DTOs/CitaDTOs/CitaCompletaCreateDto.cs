using System.ComponentModel.DataAnnotations;
using CitasCoperex.Utilidades;

namespace CitasCoperex.DTOs.CitaDTOs
{
    /// <summary>
    /// DTO para crear citas completas en el sistema. Encapsula toda la información necesaria
    /// para generar una nueva cita incluyendo datos del cliente y detalles de la cita en una sola operación.
    /// </summary>
    /// <remarks>
    /// Este DTO permite la creación de citas de manera completa, donde se registra simultáneamente:
    /// - Un nuevo cliente en el sistema
    /// - Una cita asociada a ese cliente
    /// - La asignación automática de una ventanilla disponible
    /// - El envío de correos electrónicos de confirmación
    ///
    /// Reglas de negocio aplicadas:
    /// - Restricción temporal: Un cliente (identificado por CUI) solo puede generar una cita cada 24 horas
    /// - Disponibilidad: Solo se pueden crear citas en horarios con ventanillas disponibles
    /// - Asignación automática: El sistema asigna aleatoriamente una ventanilla de las disponibles
    /// - Notificaciones: Se envían correos automáticos de confirmación y notificación
    /// </remarks>
    public class CitaCompletaCreateDto
    {
        /// <summary>
        /// Identificador del horario seleccionado para la cita.
        /// </summary>
        /// <value>ID del horario que contiene fecha, hora inicio y hora fin</value>
        public int IdHorario { get; set; }

        // Datos del cliente

        /// <summary>
        /// Nombre completo del cliente.
        /// </summary>
        /// <value>Nombre y apellidos del cliente que solicita la cita</value>
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreCliente { get; set; } = string.Empty;

        /// <summary>
        /// Número de teléfono del cliente.
        /// </summary>
        /// <value>Teléfono de contacto de exactamente 8 dígitos</value>
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El teléfono debe contener 8 dígitos")]
        [Required(ErrorMessage = "El número de teléfono es requerido")]
        public string? TelefonoCliente { get; set; }

        /// <summary>
        /// Dirección de correo electrónico del cliente.
        /// </summary>
        /// <value>Email válido para envío de confirmaciones</value>
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? EmailCliente { get; set; }

        /// <summary>
        /// Confirmación del email del cliente.
        /// </summary>
        /// <value>Debe coincidir exactamente con EmailCliente para validar la entrada correcta</value>
        [Required(ErrorMessage = "La confirmación del email es obligatoria")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        [Compare(nameof(EmailCliente), ErrorMessage = "Los correos electrónicos no coinciden")]
        [Display(Name = "Confirmar Email")]
        public string ConfirmarEmailCliente { get; set; } = string.Empty;

        /// <summary>
        /// Código Único de Identificación guatemalteco.
        /// </summary>
        /// <value>CUI válido de 13 dígitos que identifica únicamente al cliente</value>
        /// <remarks>
        /// Se valida usando CuiSinGuionesAttribute que:
        /// - Verifica formato de 13 dígitos
        /// - Valida dígito verificador
        /// - Limpia automáticamente guiones y espacios
        /// - Verifica códigos de departamento y municipio válidos
        /// </remarks>
        [CuiSinGuiones]
        [Required(ErrorMessage = "El CUI es requerido")]
        public string? Cui { get; set; }

        // Datos de la cita

        /// <summary>
        /// Observaciones adicionales para la cita.
        /// </summary>
        /// <value>Comentarios opcionales sobre la cita o necesidades específicas del cliente</value>
        public string? Observaciones { get; set; }
    }
}
