using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.HorarioVentanillaDTOs
{
    /// <summary>
    /// DTO para crear asignaciones de ventanillas a horarios específicos.
    /// Se utiliza para establecer la relación entre horarios y ventanillas, permitiendo que las citas se asignen a combinaciones específicas.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Asignar ventanillas específicas a horarios determinados en el sistema
    /// - Crear la relación HorarioVentanilla necesaria para el funcionamiento de citas
    /// - Establecer disponibilidad de ventanillas para horarios específicos
    /// - Controlar qué ventanillas están activas en cada bloque horario
    ///
    /// Contexto en el flujo de citas:
    /// - CitaCompletaService usa este DTO para asignar ventanillas automáticamente
    /// - Se crea cuando una ventanilla seleccionada aleatoriamente no tiene asignación previa al horario
    /// - Establece la base para que las citas puedan referenciar combinaciones horario-ventanilla
    /// - Permite control granular de disponibilidad por horario y ventanilla
    ///
    /// Configuración automática en AutoMapper:
    /// - Id: Se ignora (auto-generado por la base de datos)
    /// - FechaAsignacion: Se establece automáticamente como DateTime.Now
    /// - Estado: Se toma del DTO o se establece como true por defecto
    /// - IdHorario e IdVentanilla: Se mapean directamente desde el DTO
    ///
    /// Validaciones importantes:
    /// - IdHorario debe referenciar un horario existente y válido
    /// - IdVentanilla debe referenciar una ventanilla existente y activa
    /// - La combinación horario-ventanilla no debe existir previamente si Estado es true
    /// - Ambos IDs son obligatorios para garantizar integridad referencial
    ///
    /// Uso en CitaCompletaService:
    /// 1. Se selecciona una ventanilla aleatoria de las disponibles
    /// 2. Se verifica si ya existe asignación para esa ventanilla en el horario
    /// 3. Si no existe, se crea este DTO con los IDs correspondientes
    /// 4. Se persiste la asignación en la base de datos
    /// 5. Se usa la nueva asignación para crear la cita
    ///
    /// Estados de asignación:
    /// - true (Activo): La ventanilla está disponible para citas en este horario
    /// - false (Inactivo): La ventanilla está temporalmente deshabilitada para este horario
    /// - null: Se convierte automáticamente a true en el mapeo
    /// </remarks>
    public class HorarioVentanillaCreateDto
    {
        /// <summary>
        /// Identificador del horario al cual se asignará la ventanilla.
        /// </summary>
        /// <value>ID del horario que debe existir en el sistema</value>
        /// <remarks>
        /// Este campo establece la relación con un horario específico del sistema.
        ///
        /// Propósitos principales:
        /// - Vincular la asignación a un bloque temporal específico
        /// - Permitir que las citas referencien la combinación horario-ventanilla
        /// - Establecer el contexto temporal para la disponibilidad de la ventanilla
        /// - Facilitar consultas de disponibilidad por horario
        ///
        /// Validaciones críticas:
        /// - Campo obligatorio (Required) - no puede ser 0 o nulo
        /// - Debe existir un horario con este ID en la tabla Horarios
        /// - El horario debe tener fecha futura o actual para nuevas asignaciones
        /// - Se valida integridad referencial en la base de datos
        ///
        /// Uso en CitaCompletaService:
        /// - Se obtiene del citaDto.IdHorario al crear citas completas
        /// - Se usa para verificar disponibilidad antes de asignar ventanillas
        /// - Permite localizar ventanillas ya asignadas al horario específico
        /// - Base para la creación de la entidad HorarioVentanilla
        ///
        /// Relación con disponibilidad:
        /// - DisponibilidadHorarioService usa esta relación para calcular ventanillas libres
        /// - Solo horarios con al menos una ventanilla asignada pueden tener citas
        /// - La asignación determina la capacidad máxima de citas por horario
        /// </remarks>
        [Required(ErrorMessage = "El ID del horario es requerido")]
        public int IdHorario { get; set; }

        /// <summary>
        /// Identificador de la ventanilla que se asignará al horario.
        /// </summary>
        /// <value>ID de la ventanilla que debe existir y estar activa en el sistema</value>
        /// <remarks>
        /// Este campo establece qué ventanilla específica estará disponible en el horario.
        ///
        /// Propósitos de la asignación:
        /// - Determinar qué ventanilla física atenderá citas en el horario específico
        /// - Permitir distribución de carga entre múltiples ventanillas
        /// - Facilitar asignación determinística de recursos de atención
        /// - Establecer la relación necesaria para el proceso de citas
        ///
        /// Validaciones esenciales:
        /// - Campo obligatorio (Required) - no puede ser 0 o nulo
        /// - Debe existir una ventanilla con este ID en la tabla Ventanillas
        /// - La ventanilla debe estar activa (Estado = true) para nuevas asignaciones
        /// - Se verifica que no exista asignación previa activa al mismo horario
        ///
        /// Selección en CitaCompletaService:
        /// - Se obtiene aleatoriamente de la lista VentanillasLibres de HorarioDisponibleDto
        /// - Garantiza que solo se asignen ventanillas realmente disponibles
        /// - Evita conflictos al usar ventanillas ya ocupadas en el horario
        /// - Proporciona distribución equitativa de carga entre ventanillas
        ///
        /// Características de la ventanilla:
        /// - Cada ventanilla tiene un vendedor asignado para atención
        /// - El número de ventanilla es único y se usa para identificación
        /// - Solo ventanillas activas pueden recibir nuevas asignaciones
        /// - La asignación permite rastreo de utilización por ventanilla
        ///
        /// Impacto en la capacidad:
        /// - Cada asignación activa reduce la disponibilidad del horario en una unidad
        /// - La combinación horario-ventanilla determina dónde se atenderá la cita
        /// - Permite cálculos precisos de capacidad restante por horario
        /// </remarks>
        [Required(ErrorMessage = "El ID de la ventanilla es requerido")]
        public int IdVentanilla { get; set; }

        /// <summary>
        /// Estado de la asignación horario-ventanilla.
        /// </summary>
        /// <value>true si la asignación está activa, false si está inactiva, null se convierte automáticamente a true</value>
        /// <remarks>
        /// Este campo controla la disponibilidad de la asignación para nuevas citas.
        ///
        /// Estados posibles:
        /// - true (Activo): La ventanilla está disponible para citas en este horario
        /// - false (Inactivo): La asignación existe pero está temporalmente deshabilitada
        /// - null: Se convierte automáticamente a true en el mapeo de AutoMapper
        ///
        /// Configuración automática:
        /// - Valor por defecto: true (asignación activa)
        /// - AutoMapper aplica: opt.MapFrom(src => src.Estado ?? true)
        /// - Garantiza que las nuevas asignaciones estén activas por defecto
        /// - Permite control explícito del estado si es necesario
        ///
        /// Propósitos del control de estado:
        /// - Deshabilitar temporalmente ventanillas sin eliminar la asignación
        /// - Mantenimiento de ventanillas sin afectar historiales
        /// - Control de capacidad dinámico según necesidades operativas
        /// - Auditoría de cambios en disponibilidad de recursos
        ///
        /// Uso en consultas de disponibilidad:
        /// - DisponibilidadHorarioService filtra por Estado = true
        /// - Solo asignaciones activas se consideran para cálculos de disponibilidad
        /// - CitaCompletaService valida estado antes de usar asignaciones existentes
        /// - Permite manejo granular de excepciones operativas
        ///
        /// Casos de uso para estado inactivo:
        /// - Mantenimiento programado de ventanillas específicas
        /// - Problemas temporales de equipamiento o personal
        /// - Ajustes de capacidad según demanda o recursos disponibles
        /// - Suspensión temporal sin pérdida de configuración histórica
        ///
        /// Implicaciones operativas:
        /// - Estado false: La ventanilla no acepta nuevas citas en ese horario
        /// - Estado true: La ventanilla está disponible para asignación de citas
        /// - Cambios de estado afectan inmediatamente la disponibilidad calculada
        /// - Facilita gestión dinámica de recursos sin restructuración de datos
        /// </remarks>
        public bool? Estado { get; set; } = true;
    }
}
