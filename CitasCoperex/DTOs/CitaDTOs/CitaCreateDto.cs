using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.CitaDTOs
{
    /// <summary>
    /// DTO para crear citas básicas en el sistema. Se utiliza internamente cuando ya se tienen
    /// las entidades Cliente y HorarioVentanilla previamente creadas.
    /// </summary>
    /// <remarks>
    /// Este DTO es utilizado principalmente por el servicio CitaCompletaService después de:
    /// - Crear o encontrar un cliente existente
    /// - Asignar una ventanilla y crear/encontrar la relación HorarioVentanilla
    /// - Validar disponibilidad y restricciones temporales
    ///
    /// A diferencia de CitaCompletaCreateDto, este DTO requiere que las entidades relacionadas
    /// ya existan en la base de datos, ya que trabaja con IDs específicos.
    ///
    /// Flujo típico de uso:
    /// 1. Se crea primero el Cliente (si no existe)
    /// 2. Se crea/encuentra la relación HorarioVentanilla
    /// 3. Se usa este DTO para crear la Cita con las referencias correctas
    /// </remarks>
    public class CitaCreateDto
    {
        /// <summary>
        /// Identificador de la relación HorarioVentanilla que define cuándo y dónde será la cita.
        /// </summary>
        /// <value>ID de la entidad HorarioVentanilla que combina horario específico con ventanilla asignada</value>
        /// <remarks>
        /// Esta relación debe existir previamente en la base de datos y define:
        /// - El horario específico (fecha, hora inicio, hora fin)
        /// - La ventanilla asignada para atender al cliente
        /// - El estado de disponibilidad de esa combinación
        /// </remarks>
        [Required(ErrorMessage = "El ID del horario ventanilla es requerido")]
        public int IdHorarioVentanilla { get; set; }

        /// <summary>
        /// Identificador del cliente que solicita la cita.
        /// </summary>
        /// <value>ID de la entidad Cliente previamente registrada en el sistema</value>
        /// <remarks>
        /// El cliente debe estar previamente registrado en la base de datos con:
        /// - Información personal (nombre, teléfono, email)
        /// - CUI válido y único
        /// - Estado activo
        /// </remarks>
        [Required(ErrorMessage = "El ID del cliente es requerido")]
        public int IdCliente { get; set; }

        /// <summary>
        /// Observaciones adicionales para la cita.
        /// </summary>
        /// <value>Comentarios opcionales sobre necesidades específicas, propósito de la cita o información relevante</value>
        /// <remarks>
        /// Campo opcional que permite al cliente o al sistema agregar información contextual
        /// que pueda ser útil para el vendedor al momento de la atención.
        /// </remarks>
        public string? Observaciones { get; set; }
    }
}
