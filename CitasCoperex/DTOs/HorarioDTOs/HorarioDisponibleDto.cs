namespace CitasCoperex.DTOs.HorarioDTOs
{
    /// <summary>
    /// DTO para mostrar información de horarios con disponibilidad de ventanillas.
    /// Se utiliza para consultar y mostrar horarios que tienen al menos una ventanilla libre para nuevas citas.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Mostrar horarios disponibles en interfaces de selección de citas
    /// - Consultar disponibilidad en tiempo real antes de crear citas
    /// - Proporcionar información detallada sobre ventanillas libres por horario
    /// - Facilitar la asignación automática de ventanillas en CitaCompletaService
    ///
    /// Flujo típico de uso:
    /// 1. DisponibilidadHorarioService consulta horarios con ventanillas disponibles
    /// 2. Se filtran solo horarios que tengan al menos una ventanilla libre
    /// 3. Se calcula dinámicamente el número de ventanillas disponibles
    /// 4. Se proporciona lista específica de números de ventanillas libres
    /// 5. El usuario o sistema puede seleccionar un horario para crear la cita
    ///
    /// Lógica de disponibilidad:
    /// - Solo se incluyen horarios con al menos una ventanilla libre
    /// - VentanillasDisponibles = Total ventanillas activas - Ventanillas ya asignadas
    /// - VentanillasLibres contiene los números específicos de ventanillas no asignadas
    /// - Se consideran solo ventanillas con Estado = true (activas)
    ///
    /// Relación con otros componentes:
    /// - Generado por DisponibilidadHorarioService.GetHorariosDisponiblesPorFechaAsync()
    /// - Utilizado en CitaCompletaService para validar disponibilidad antes de crear citas
    /// - Consumido por interfaces de usuario para mostrar opciones al cliente
    /// - Base para la asignación aleatoria de ventanillas en el proceso de creación de citas
    ///
    /// Optimizaciones de rendimiento:
    /// - Cálculos realizados en memoria después de cargar datos necesarios
    /// - Incluye eager loading de navegaciones para evitar consultas adicionales
    /// - Filtrado eficiente usando LINQ para reducir transferencia de datos
    /// - Ordenamiento por HoraInicio para presentación consistente al usuario
    /// </remarks>
    public class HorarioDisponibleDto
    {
        /// <summary>
        /// Identificador único del horario en el sistema.
        /// </summary>
        /// <value>ID del horario que corresponde a la tabla Horarios</value>
        /// <remarks>
        /// Este ID se utiliza para:
        /// - Referenciar el horario específico al crear nuevas citas
        /// - Establecer la relación en HorarioVentanilla al asignar ventanillas
        /// - Validar disponibilidad antes de confirmar una cita
        /// - Consultar información adicional del horario si es necesario
        ///
        /// Propósitos en el flujo:
        /// - CitaCompletaService usa este ID para crear la relación HorarioVentanilla
        /// - Se pasa como parámetro en TieneVentanillasDisponiblesAsync para validaciones
        /// - Permite navegación hacia la entidad Horario completa si se requiere
        /// - Clave para operaciones de auditoría y trazabilidad de asignaciones
        /// </remarks>
        public int IdHorario { get; set; }

        /// <summary>
        /// Fecha del horario disponible.
        /// </summary>
        /// <value>Fecha específica del horario que tiene ventanillas disponibles</value>
        /// <remarks>
        /// Esta fecha representa:
        /// - El día específico para el cual hay disponibilidad de ventanillas
        /// - Solo incluye fechas >= DateTime.Now (fechas futuras o actuales)
        /// - Permite al usuario identificar el día de su potencial cita
        /// - Base para agrupación y filtrado de horarios por fecha
        ///
        /// Validaciones y filtros:
        /// - GetFechasDisponiblesAsync() filtra por fechas >= hoy
        /// - GetHorariosDisponiblesPorFechaAsync() busca horarios de esta fecha específica
        /// - Solo se incluyen fechas que tengan al menos un horario con ventanillas libres
        ///
        /// Uso en interfaces:
        /// - Mostrar calendarios de fechas disponibles
        /// - Agrupar horarios por fecha para mejor presentación
        /// - Validar que el usuario seleccione fechas futuras válidas
        /// </remarks>
        public DateOnly Fecha { get; set; }

        /// <summary>
        /// Hora de inicio del horario disponible.
        /// </summary>
        /// <value>Hora específica de inicio del bloque horario</value>
        /// <remarks>
        /// Esta hora define:
        /// - El momento exacto de inicio del bloque de tiempo disponible
        /// - Usado para ordenamiento cronológico de horarios (OrderBy)
        /// - Información presentada al usuario para selección de horario
        /// - Base para validaciones de horarios conflictivos o solapados
        ///
        /// Características:
        /// - Formato TimeOnly para precisión temporal sin fecha
        /// - Utilizado en ordenamiento automático de resultados por hora
        /// - Permite al cliente identificar el horario específico deseado
        /// - Combinado con Fecha proporciona timestamp completo del bloque
        ///
        /// Relación con el proceso:
        /// - Mostrado en interfaces de selección para decisión del usuario
        /// - Usado para calcular duración total del bloque (HoraFin - HoraInicio)
        /// - Referencia temporal para coordinación de citas múltiples
        /// </remarks>
        public TimeOnly HoraInicio { get; set; }

        /// <summary>
        /// Hora de finalización del horario disponible.
        /// </summary>
        /// <value>Hora específica de finalización del bloque horario</value>
        /// <remarks>
        /// Esta hora define:
        /// - El momento exacto de finalización del bloque de tiempo disponible
        /// - Límite temporal para la duración de citas en este horario
        /// - Información complementaria para el usuario sobre duración del servicio
        /// - Referencia para validaciones de horarios consecutivos
        ///
        /// Propósitos:
        /// - Informar al cliente sobre la duración total del bloque de atención
        /// - Calcular tiempo disponible para el servicio (HoraFin - HoraInicio)
        /// - Validar que no existan conflictos con horarios posteriores
        /// - Proporcionar información completa del bloque temporal
        ///
        /// Consideraciones:
        /// - Junto con HoraInicio define el rango temporal completo
        /// - Usado para estimaciones de tiempo de servicio
        /// - Permite planificación adecuada de recursos y personal
        /// - Facilita coordinación de horarios en el sistema
        /// </remarks>
        public TimeOnly HoraFin { get; set; }

        /// <summary>
        /// Número total de ventanillas disponibles para el horario.
        /// </summary>
        /// <value>Cantidad de ventanillas libres que pueden asignarse para nuevas citas</value>
        /// <remarks>
        /// Este número representa:
        /// - Cantidad exacta de ventanillas disponibles para asignar
        /// - Cálculo dinámico: Total ventanillas activas - Ventanillas ya asignadas
        /// - Capacidad restante del horario para nuevas citas
        /// - Métrica para priorización de horarios con mayor disponibilidad
        ///
        /// Cálculo automático:
        /// - Se obtiene contando ventanillas activas (Estado = true)
        /// - Se restan ventanillas ya asignadas en HorarioVentanilla (Estado = true)
        /// - Solo horarios con VentanillasDisponibles > 0 se incluyen en el resultado
        /// - Se recalcula en cada consulta para mantener precisión en tiempo real
        ///
        /// Usos estratégicos:
        /// - Mostrar al usuario cuántas opciones tiene disponibles
        /// - Algoritmos de balanceamiento de carga entre horarios
        /// - Métricas de utilización del sistema de citas
        /// - Validación de capacidad antes de confirmar asignaciones
        ///
        /// Importancia para UX:
        /// - Permite al usuario ver horarios con más disponibilidad
        /// - Facilita decisiones informadas sobre selección de horario
        /// - Proporciona transparencia sobre capacidad del sistema
        /// </remarks>
        public int VentanillasDisponibles { get; set; }

        /// <summary>
        /// Lista de números específicos de ventanillas libres para el horario.
        /// </summary>
        /// <value>Colección de números de ventanillas no asignadas que pueden utilizarse</value>
        /// <remarks>
        /// Esta lista contiene:
        /// - Números específicos de ventanillas disponibles para asignación
        /// - Solo ventanillas con Estado = true (activas en el sistema)
        /// - Ventanillas que NO están asignadas en HorarioVentanilla para este horario
        /// - Información detallada para asignación precisa en CitaCompletaService
        ///
        /// Generación de la lista:
        /// - Se consultan todas las ventanillas activas del sistema
        /// - Se obtienen ventanillas ya asignadas al horario específico
        /// - Se filtran las activas que NO están en las asignadas
        /// - Resultado: números específicos disponibles para nuevas asignaciones
        ///
        /// Propósitos en el sistema:
        /// - CitaCompletaService selecciona aleatoriamente de esta lista
        /// - Garantiza que las asignaciones sean a ventanillas realmente disponibles
        /// - Facilita algoritmos de distribución equitativa de carga
        /// - Proporciona información específica para auditoría y debugging
        ///
        /// Ventajas del detalle específico:
        /// - Permite asignación determinística de ventanillas
        /// - Facilita balanceamiento de carga entre ventanillas
        /// - Proporciona transparencia total sobre disponibilidad
        /// - Habilita algoritmos inteligentes de asignación futura
        ///
        /// Uso en CitaCompletaService:
        /// - Se selecciona un número aleatorio de esta lista
        /// - Se crea HorarioVentanilla con el IdHorario y ventanilla seleccionada
        /// - Garantiza integridad y evita conflictos de asignación
        ///
        /// Inicialización:
        /// - Se inicializa como List&lt;int&gt;() vacía por defecto
        /// - Se puebla dinámicamente en DisponibilidadHorarioService
        /// - Solo contiene valores cuando VentanillasDisponibles > 0
        /// </remarks>
        public List<int> VentanillasLibres { get; set; } = new List<int>();
    }
}
