using CitasCoperex.DTOs.CitaDTOs;
using CitasCoperex.DTOs.HorarioDTOs;
using CitasCoperex.DTOs.VentanillaDTOs;

namespace CitasCoperex.DTOs.HorarioVentanillaDTOs
{
    /// <summary>
    /// DTO para leer información completa de asignaciones horario-ventanilla con todas sus navegaciones.
    /// Se utiliza para mostrar la relación completa entre horarios, ventanillas y las citas asociadas.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Mostrar asignaciones completas de horarios y ventanillas con información contextual
    /// - Consultar todas las citas asociadas a una combinación horario-ventanilla específica
    /// - Proporcionar información detallada para administración y monitoreo del sistema
    /// - Facilitar análisis de utilización de recursos y capacidad
    ///
    /// Navegaciones incluidas:
    /// - Horario: Información básica del horario (fecha, hora inicio, hora fin) vía HorarioSimpleReadDto
    /// - Ventanilla: Información básica de la ventanilla vía VentanillaSimpleReadDto
    /// - Citas: Lista completa de todas las citas asignadas a esta combinación horario-ventanilla
    ///
    /// Configuración en AutoMapper:
    /// - Se mapea desde la entidad HorarioVentanilla
    /// - Incluye navegaciones: IdHorarioNavigation → Horario, IdVentanillaNavigation → Ventanilla
    /// - Las citas se cargan automáticamente si están configuradas las navegaciones inversas
    /// - Optimizada para consultas que requieren información completa del contexto
    ///
    /// Casos de uso principales:
    /// - Administración: Visualizar asignaciones completas con contexto
    /// - Monitoreo: Analizar utilización de horarios y ventanillas específicas
    /// - Reportes: Generar informes de capacidad y ocupación
    /// - Auditoría: Rastrear historial de asignaciones y su utilización
    ///
    /// Diferencias con otros DTOs:
    /// - HorarioVentanillaCreateDto: Para crear nuevas asignaciones
    /// - HorarioVentanillaSimpleReadDto: Solo información básica sin navegaciones
    /// - HorarioVentanillaReadDto: Información completa con todas las relaciones
    ///
    /// Optimizaciones de rendimiento:
    /// - Usar eager loading para cargar navegaciones eficientemente
    /// - Considerar paginación para listas grandes de citas
    /// - Filtrar por Estado activo cuando solo se necesiten asignaciones vigentes
    /// - Usar projection cuando no se necesiten todas las propiedades de navegación
    ///
    /// Relación con el sistema de citas:
    /// - Cada cita referencia una instancia de HorarioVentanilla específica
    /// - La lista de Citas muestra todas las citas programadas para esta combinación
    /// - Permite análisis de carga y distribución de citas por recurso
    /// - Facilita identificación de patrones de uso y optimización de recursos
    /// </remarks>
    public class HorarioVentanillaReadDto
    {
        /// <summary>
        /// Identificador único de la asignación horario-ventanilla.
        /// </summary>
        /// <value>ID auto-generado por la base de datos al crear la asignación</value>
        /// <remarks>
        /// Este ID se utiliza como:
        /// - Clave primaria única para identificar la asignación específica
        /// - Foreign key en la tabla Citas para referenciar la combinación horario-ventanilla
        /// - Identificador para operaciones CRUD sobre asignaciones específicas
        /// - Clave para auditoría y trazabilidad de cambios en asignaciones
        ///
        /// Características técnicas:
        /// - Auto-generado por la base de datos (Identity)
        /// - Único e inmutable después de la creación
        /// - Usado como IdHorarioVentanilla en CitaReadDto para establecer la relación
        /// - Facilita consultas específicas sobre asignaciones individuales
        ///
        /// Uso en relaciones:
        /// - Las citas referencian este ID para indicar dónde y cuándo ocurrirán
        /// - Permite navegación inversa desde citas hacia información de horario y ventanilla
        /// - Base para consultas de utilización y análisis de capacidad
        /// - Clave para operaciones de mantenimiento y actualización de asignaciones
        /// </remarks>
        public int Id { get; set; }

        /// <summary>
        /// Identificador del horario asociado a esta asignación.
        /// </summary>
        /// <value>ID del horario que forma parte de la relación</value>
        /// <remarks>
        /// Este campo mantiene la referencia directa al horario específico.
        ///
        /// Propósitos de la referencia:
        /// - Establecer la relación con la entidad Horario
        /// - Facilitar consultas y joins cuando se necesite información del horario
        /// - Permitir filtrado de asignaciones por horario específico
        /// - Base para validaciones de integridad referencial
        ///
        /// Uso en consultas:
        /// - Filtrar asignaciones por fecha específica usando horarios
        /// - Agrupar asignaciones por horario para análisis de capacidad
        /// - Validar consistencia entre navegación y foreign key
        /// - Optimizar consultas que solo necesitan el ID sin cargar navegación completa
        ///
        /// Relación con navegación:
        /// - Corresponde al ID de la navegación Horario (HorarioSimpleReadDto)
        /// - Permite acceso directo al ID cuando la navegación no está cargada
        /// - Usado para verificar coherencia de datos en validaciones
        /// </remarks>
        public int IdHorario { get; set; }

        /// <summary>
        /// Identificador de la ventanilla asociada a esta asignación.
        /// </summary>
        /// <value>ID de la ventanilla que forma parte de la relación</value>
        /// <remarks>
        /// Este campo mantiene la referencia directa a la ventanilla específica.
        ///
        /// Propósitos de identificación:
        /// - Establecer la relación con la entidad Ventanilla
        /// - Facilitar consultas de asignaciones por ventanilla específica
        /// - Permitir análisis de utilización por ventanilla individual
        /// - Base para balanceamiento de carga entre ventanillas
        ///
        /// Uso en análisis:
        /// - Calcular utilización promedio por ventanilla
        /// - Identificar ventanillas con mayor o menor demanda
        /// - Filtrar asignaciones para mantenimiento de ventanillas específicas
        /// - Generar reportes de eficiencia por recurso físico
        ///
        /// Relación con navegación:
        /// - Corresponde al ID de la navegación Ventanilla (VentanillaSimpleReadDto)
        /// - Permite consultas optimizadas cuando solo se necesita el ID
        /// - Usado para validaciones de consistencia de datos
        /// - Facilita operaciones que requieren identificación rápida de ventanilla
        /// </remarks>
        public int IdVentanilla { get; set; }

        /// <summary>
        /// Estado actual de la asignación horario-ventanilla.
        /// </summary>
        /// <value>true si está activa, false si está inactiva, null para estados indefinidos</value>
        /// <remarks>
        /// Este campo controla la disponibilidad operativa de la asignación.
        ///
        /// Estados operativos:
        /// - true (Activo): La asignación está operativa y puede recibir nuevas citas
        /// - false (Inactivo): Asignación deshabilitada temporalmente por mantenimiento u otras razones
        /// - null: Estado indefinido o en transición (poco común en operación normal)
        ///
        /// Impacto en disponibilidad:
        /// - Solo asignaciones con Estado = true se consideran en cálculos de disponibilidad
        /// - DisponibilidadHorarioService filtra por Estado activo al calcular ventanillas libres
        /// - CitaCompletaService valida estado antes de usar asignaciones existentes
        /// - Cambios de estado afectan inmediatamente la capacidad calculada del sistema
        ///
        /// Casos de uso para control de estado:
        /// - Mantenimiento: Deshabilitar ventanillas específicas sin eliminar configuración
        /// - Gestión de recursos: Ajustar capacidad dinámicamente según disponibilidad de personal
        /// - Operaciones especiales: Reservar combinaciones para eventos o situaciones especiales
        /// - Auditoría: Mantener historial de asignaciones sin afectar operación actual
        ///
        /// Consideraciones administrativas:
        /// - Estado false preserva historial pero impide nuevas asignaciones
        /// - Cambios de estado requieren coordinación con personal operativo
        /// - Estados temporales permiten flexibilidad operativa sin reestructuración
        /// - Facilita gestión granular de excepciones y situaciones especiales
        /// </remarks>
        public bool? Estado { get; set; }

        /// <summary>
        /// Fecha y hora cuando se creó esta asignación en el sistema.
        /// </summary>
        /// <value>Timestamp de creación de la asignación, o null si no se registró</value>
        /// <remarks>
        /// Campo de auditoría que registra cuándo se estableció la asignación.
        ///
        /// Propósitos de auditoría:
        /// - Rastrear cuándo se configuraron asignaciones específicas
        /// - Análisis temporal de crecimiento y configuración del sistema
        /// - Historial de cambios en la estructura de horarios y ventanillas
        /// - Base para reportes de evolución del sistema
        ///
        /// Configuración automática:
        /// - Se establece como DateTime.Now al crear nuevas asignaciones vía AutoMapper
        /// - Inmutable después de la creación inicial
        /// - Puede ser null en asignaciones migradas o importadas sin timestamp
        /// - Usado para ordenamiento cronológico de asignaciones
        ///
        /// Usos analíticos:
        /// - Identificar períodos de configuración intensa
        /// - Correlacionar asignaciones con eventos del sistema
        /// - Análisis de patrones temporales en configuración de recursos
        /// - Soporte para investigación de problemas históricos
        ///
        /// Consideraciones operativas:
        /// - No afecta la funcionalidad operativa de la asignación
        /// - Información valiosa para administración y mantenimiento
        /// - Facilita trazabilidad de cambios en configuración
        /// - Soporte para auditorías y compliance organizacional
        /// </remarks>
        public DateTime? FechaAsignacion { get; set; }

        // Propiedades de navegación

        /// <summary>
        /// Información básica del horario asociado a esta asignación.
        /// </summary>
        /// <value>Datos del horario incluyendo fecha, hora inicio y hora fin, o null si no está cargado</value>
        /// <remarks>
        /// Esta navegación proporciona contexto temporal de la asignación.
        ///
        /// Información incluida via HorarioSimpleReadDto:
        /// - Id: Identificador único del horario
        /// - Fecha: Día específico del horario (DateOnly)
        /// - HoraInicio: Hora de inicio del bloque (TimeOnly)
        /// - HoraFin: Hora de finalización del bloque (TimeOnly)
        ///
        /// Ventajas de la navegación simple:
        /// - Información temporal suficiente sin sobrecarga de datos
        /// - Optimizada para rendimiento al evitar navegaciones complejas
        /// - Facilita presentación de datos en interfaces de usuario
        /// - Proporciona contexto completo para identificación temporal
        ///
        /// Uso en presentación:
        /// - Mostrar fecha y horarios en listados administrativos
        /// - Facilitar identificación temporal de asignaciones
        /// - Proporcionar contexto para análisis de utilización
        /// - Base para agrupación y filtrado por criterios temporales
        ///
        /// Configuración en AutoMapper:
        /// - Se mapea desde IdHorarioNavigation de la entidad HorarioVentanilla
        /// - Carga automática con eager loading cuando se especifica
        /// - Puede ser null si no se incluye en la consulta o si el horario fue eliminado
        /// </remarks>
        public HorarioSimpleReadDto? Horario { get; set; }

        /// <summary>
        /// Información básica de la ventanilla asociada a esta asignación.
        /// </summary>
        /// <value>Datos de la ventanilla incluyendo número y vendedor, o null si no está cargado</value>
        /// <remarks>
        /// Esta navegación proporciona contexto del recurso físico de la asignación.
        ///
        /// Información incluida via VentanillaSimpleReadDto:
        /// - Id: Identificador único de la ventanilla
        /// - Numero: Número identificativo de la ventanilla
        /// - Estado: Estado operativo de la ventanilla
        /// - Información del vendedor asignado (si está incluida)
        ///
        /// Ventajas de la navegación simple:
        /// - Información esencial sin complejidad innecesaria
        /// - Optimizada para consultas frecuentes de administración
        /// - Facilita identificación rápida del recurso físico
        /// - Proporciona contexto suficiente para operaciones normales
        ///
        /// Uso en operaciones:
        /// - Identificar dónde físicamente ocurrirán las citas
        /// - Mostrar información del vendedor responsable
        /// - Facilitar coordinación de recursos y personal
        /// - Base para análisis de eficiencia por ventanilla
        ///
        /// Configuración en AutoMapper:
        /// - Se mapea desde IdVentanillaNavigation de la entidad HorarioVentanilla
        /// - Incluye información del vendedor si está configurada la navegación anidada
        /// - Puede ser null si no se carga o si la ventanilla fue desactivada
        /// - Optimizada para casos de uso administrativos comunes
        /// </remarks>
        public VentanillaSimpleReadDto? Ventanilla { get; set; }

        /// <summary>
        /// Lista de todas las citas asociadas a esta combinación horario-ventanilla.
        /// </summary>
        /// <value>Colección de citas completas que están programadas para esta asignación</value>
        /// <remarks>
        /// Esta colección muestra todas las citas que utilizan esta asignación específica.
        ///
        /// Contenido de la lista:
        /// - Cada CitaReadDto incluye información completa de la cita
        /// - Datos del cliente, estado de la cita, fechas y observaciones
        /// - Navegaciones hacia cliente, horario-ventanilla completos
        /// - Historial completo de citas para esta combinación específica
        ///
        /// Usos analíticos y operativos:
        /// - Calcular utilización real de cada asignación horario-ventanilla
        /// - Identificar patrones de demanda por horario y ventanilla
        /// - Generar reportes de eficiencia y ocupación
        /// - Facilitar análisis de balanceamiento de carga
        ///
        /// Consideraciones de rendimiento:
        /// - Lista puede ser extensa para asignaciones muy utilizadas
        /// - Considerar paginación o filtrado para mejorar rendimiento
        /// - Usar lazy loading cuando no se necesite información de citas
        /// - Optimizar consultas con proyección cuando solo se necesiten estadísticas
        ///
        /// Inicialización y configuración:
        /// - Se inicializa como lista vacía por defecto
        /// - Se puebla automáticamente con navegación inversa si está configurada
        /// - Incluye tanto citas activas como históricas según configuración
        /// - Ordenamiento típico por fecha de creación o fecha de cita
        ///
        /// Valor para administración:
        /// - Visibilidad completa de utilización de recursos
        /// - Base para decisiones de optimización de horarios y ventanillas
        /// - Facilita identificación de cuellos de botella
        /// - Soporte para planificación de capacidad futura
        /// </remarks>
        public List<CitaReadDto> Citas { get; set; } = new List<CitaReadDto>();
    }
}