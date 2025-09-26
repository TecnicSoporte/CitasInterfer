using CitasCoperex.DTOs.ClientesDTOs;
using CitasCoperex.DTOs.HorarioVentanillaDTOs;

namespace CitasCoperex.DTOs.CitaDTOs
{
    /// <summary>
    /// DTO para leer y mostrar información completa de citas existentes en el sistema.
    /// Incluye todas las navegaciones necesarias para mostrar datos relacionados sin consultas adicionales.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Mostrar información completa de citas creadas
    /// - Retornar datos después de operaciones de creación exitosas
    /// - Consultas que requieren información detallada del cliente y horario
    ///
    /// Incluye navegaciones eager loading hacia:
    /// - HorarioVentanilla: Información completa del horario, ventanilla y vendedor asignado
    /// - Cliente: Datos completos del cliente que solicita la cita
    ///
    /// Es el DTO principal de respuesta para operaciones relacionadas con citas,
    /// proporcionando una vista completa y estructurada de toda la información relevante.
    /// </remarks>
    public class CitaReadDto
    {
        /// <summary>
        /// Identificador único de la cita en el sistema.
        /// </summary>
        /// <value>ID auto-generado por la base de datos al crear la cita</value>
        public int Id { get; set; }

        /// <summary>
        /// Identificador de la relación HorarioVentanilla asociada a esta cita.
        /// </summary>
        /// <value>ID de la entidad HorarioVentanilla que define horario y ventanilla asignada</value>
        /// <remarks>
        /// Esta propiedad es el ID de referencia, mientras que la navegación completa
        /// está disponible en la propiedad HorarioVentanilla.
        /// </remarks>
        public int IdHorarioVentanilla { get; set; }

        /// <summary>
        /// Identificador del cliente que solicita la cita.
        /// </summary>
        /// <value>ID del cliente registrado en el sistema</value>
        /// <remarks>
        /// Esta propiedad es el ID de referencia, mientras que la información completa
        /// del cliente está disponible en la propiedad Cliente.
        /// </remarks>
        public int IdCliente { get; set; }

        /// <summary>
        /// Fecha y hora de creación de la cita en el sistema.
        /// </summary>
        /// <value>Timestamp de cuando se registró la cita, generado automáticamente</value>
        /// <remarks>
        /// Esta fecha se establece automáticamente al momento de crear la cita
        /// y es útil para auditoría y control de las 24 horas entre citas del mismo cliente.
        /// </remarks>
        public DateTime FechaCreacion { get; set; }

        /// <summary>
        /// Estado actual de la cita.
        /// </summary>
        /// <value>true si la cita está activa/válida, false si ha sido cancelada o anulada</value>
        /// <remarks>
        /// Se establece como true por defecto al crear la cita.
        /// Puede cambiar a false si la cita es cancelada o el sistema la marca como inválida.
        /// </remarks>
        public bool Estado { get; set; }

        /// <summary>
        /// Observaciones adicionales sobre la cita.
        /// </summary>
        /// <value>Comentarios opcionales proporcionados al crear la cita</value>
        /// <remarks>
        /// Campo opcional que puede contener:
        /// - Necesidades específicas del cliente
        /// - Propósito de la visita
        /// - Información relevante para el vendedor
        /// - Notas del sistema sobre la cita
        /// </remarks>
        public string? Observaciones { get; set; }

        // Propiedades de navegación

        /// <summary>
        /// Información completa del horario y ventanilla asignada para esta cita.
        /// </summary>
        /// <value>DTO con datos del horario (fecha, horas) y ventanilla (número, vendedor) asignada</value>
        /// <remarks>
        /// Esta navegación incluye:
        /// - Horario: fecha, hora inicio, hora fin
        /// - Ventanilla: número, estado, vendedor asignado
        /// - Información del vendedor que atenderá la cita
        ///
        /// Permite mostrar toda la información temporal y de ubicación sin consultas adicionales.
        /// </remarks>
        public HorarioVentanillaReadDto? HorarioVentanilla { get; set; }

        /// <summary>
        /// Información completa del cliente que solicita la cita.
        /// </summary>
        /// <value>DTO con todos los datos del cliente registrado</value>
        /// <remarks>
        /// Esta navegación incluye:
        /// - Datos personales: nombre, teléfono, email
        /// - Identificación: CUI
        /// - Información del registro: fecha de registro, estado
        ///
        /// Permite mostrar información completa del cliente sin consultas adicionales.
        /// </remarks>
        public ClienteReadDto? Cliente { get; set; }
    }
}
