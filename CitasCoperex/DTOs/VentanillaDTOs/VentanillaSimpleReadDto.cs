namespace CitasCoperex.DTOs.VentanillaDTOs
{
    /// <summary>
    /// DTO para leer información básica de ventanillas sin navegaciones complejas.
    /// Se utiliza como navegación en otros DTOs donde se necesita información esencial de la ventanilla sin sobrecarga de datos.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Navegaciones en HorarioVentanillaReadDto para mostrar datos básicos de la ventanilla
    /// - Consultas donde solo se requiere información identificativa de la ventanilla
    /// - Optimizar rendimiento evitando cargar navegaciones innecesarias como vendedor completo
    /// - Proporcionar información suficiente para identificación física de la ventanilla
    ///
    /// Diferencias con otros DTOs de ventanilla:
    /// - VentanillaReadDto: Incluye navegación completa hacia VendedorReadDto
    /// - VentanillaSimpleReadDto: Solo información básica con IdVendedor en lugar de navegación
    /// - Enfoque: Optimización de rendimiento vs completitud de información
    ///
    /// Casos de uso principales:
    /// - Navegación desde HorarioVentanilla para mostrar datos básicos de la ventanilla
    /// - Listados simples donde no se necesita información completa del vendedor
    /// - Componentes de UI que solo requieren identificación de ventanilla
    /// - Optimización de queries donde las navegaciones complejas son innecesarias
    ///
    /// Mapeo en AutoMapper:
    /// - Se mapea directamente desde la entidad Ventanilla
    /// - CreateMap&lt;Ventanilla, VentanillaSimpleReadDto&gt;() sin configuraciones especiales
    /// - Mapeo automático de propiedades por convención de nombres
    /// - IdVendedor se mapea directamente sin cargar navegación
    ///
    /// Ventajas de simplicidad:
    /// - Reduce transferencia de datos innecesarios
    /// - Mejora rendimiento al evitar joins complejos hacia vendedor
    /// - Facilita caching por su estructura simple
    /// - Apropiado para navegaciones donde el contexto del vendedor no es crítico
    ///
    /// Relación con HorarioVentanillaReadDto:
    /// - Se usa como propiedad de navegación Ventanilla
    /// - Proporciona identificación física suficiente sin sobrecarga
    /// - Permite identificar número de ventanilla y estado operativo
    /// - IdVendedor disponible para consultas adicionales si se requiere
    /// </remarks>
    public class VentanillaSimpleReadDto
    {
        /// <summary>
        /// Identificador único de la ventanilla en el sistema.
        /// </summary>
        /// <value>ID auto-generado por la base de datos al crear la ventanilla</value>
        /// <remarks>
        /// Este ID se utiliza para:
        /// - Identificar de manera única cada ventanilla en el sistema
        /// - Establecer relaciones con HorarioVentanilla
        /// - Referencias en operaciones CRUD cuando se necesita la ventanilla completa
        /// - Clave para navegación hacia información más detallada si es necesario
        ///
        /// Características:
        /// - Auto-generado por la base de datos (Identity)
        /// - Único e inmutable después de la creación
        /// - Usado como foreign key en tablas relacionadas como HorarioVentanilla
        /// - Facilita operaciones de auditoría y trazabilidad
        ///
        /// En el contexto de navegaciones:
        /// - Permite identificar específicamente la ventanilla asociada
        /// - Facilita consultas adicionales si se requiere más información
        /// - Clave para operaciones de actualización o mantenimiento
        /// - Referencia para localizar la ventanilla física en el sistema
        /// </remarks>
        public int Id { get; set; }

        /// <summary>
        /// Número identificativo de la ventanilla.
        /// </summary>
        /// <value>Número único que identifica físicamente la ventanilla</value>
        /// <remarks>
        /// Este número representa la identificación física de la ventanilla.
        ///
        /// Propósitos de identificación:
        /// - Identificar físicamente la ubicación de atención
        /// - Número visible para clientes y personal operativo
        /// - Referencia clara para coordinación y comunicación
        /// - Base para instrucciones de ubicación a clientes
        ///
        /// Características del número:
        /// - Único en todo el sistema de ventanillas
        /// - Corresponde a la numeración física del local
        /// - Usado para mostrar "Ventanilla #X" en interfaces
        /// - Inmutable para mantener consistencia operativa
        ///
        /// Uso operativo:
        /// - Mostrado en confirmaciones de citas ("Su cita es en Ventanilla 3")
        /// - Usado por personal para dirigir clientes
        /// - Referencia en comunicaciones internas
        /// - Base para instrucciones de ubicación física
        ///
        /// En navegaciones:
        /// - HorarioVentanillaReadDto usa este número para mostrar dónde ocurrirá la atención
        /// - Facilita identificación rápida sin necesidad de cargar más datos
        /// - Información esencial para presentación al usuario
        /// </remarks>
        public int Numero { get; set; }

        /// <summary>
        /// Estado operativo actual de la ventanilla.
        /// </summary>
        /// <value>true si está activa, false si está inactiva, null para estados indefinidos</value>
        /// <remarks>
        /// Este campo controla la disponibilidad operativa de la ventanilla.
        ///
        /// Estados operativos:
        /// - true (Activa): La ventanilla está operativa y puede recibir asignaciones de horarios
        /// - false (Inactiva): Ventanilla deshabilitada temporalmente por mantenimiento u otras razones
        /// - null: Estado indefinido o en transición (poco común en operación normal)
        ///
        /// Impacto en disponibilidad:
        /// - Solo ventanillas con Estado = true se consideran en cálculos de disponibilidad
        /// - DisponibilidadHorarioService filtra por Estado activo al calcular ventanillas libres
        /// - CitaCompletaService valida estado antes de asignar ventanillas a horarios
        /// - Cambios de estado afectan inmediatamente la capacidad calculada del sistema
        ///
        /// Casos de uso para control de estado:
        /// - Mantenimiento: Deshabilitar ventanillas específicas sin eliminar configuración
        /// - Gestión de recursos: Ajustar capacidad según disponibilidad de personal o equipamiento
        /// - Operaciones especiales: Reservar ventanillas para eventos o situaciones especiales
        /// - Auditoría: Mantener historial de ventanillas sin afectar operación actual
        ///
        /// En navegaciones simples:
        /// - Permite verificar rápidamente si la ventanilla está operativa
        /// - Información crítica para validaciones sin cargar datos adicionales
        /// - Base para filtrado de ventanillas disponibles
        /// - Contexto operativo inmediato para toma de decisiones
        ///
        /// Consideraciones administrativas:
        /// - Estado false preserva configuración pero impide nuevas asignaciones
        /// - Cambios de estado requieren coordinación con personal operativo
        /// - Estados temporales permiten flexibilidad operativa sin reestructuración
        /// </remarks>
        public bool? Estado { get; set; }

        /// <summary>
        /// Identificador del vendedor asignado a esta ventanilla.
        /// </summary>
        /// <value>ID del vendedor responsable de la ventanilla, o null si no hay asignación</value>
        /// <remarks>
        /// Este campo establece qué vendedor es responsable de atender en esta ventanilla.
        ///
        /// Propósitos de la asignación:
        /// - Identificar quién será responsable de la atención en la ventanilla
        /// - Permitir consultas adicionales del vendedor si se requiere información completa
        /// - Facilitar coordinación operativa con personal específico
        /// - Base para reportes de productividad por vendedor
        ///
        /// Diferencia con VentanillaReadDto:
        /// - VentanillaSimpleReadDto: Solo incluye IdVendedor (foreign key)
        /// - VentanillaReadDto: Incluye navegación completa hacia VendedorReadDto
        /// - Optimización: Evita cargar datos del vendedor cuando no son necesarios
        /// - Flexibilidad: Permite consulta posterior del vendedor si se requiere
        ///
        /// Uso en navegaciones optimizadas:
        /// - HorarioVentanillaReadDto puede mostrar ventanilla sin cargar datos del vendedor
        /// - Permite identificación básica de responsabilidad sin sobrecarga
        /// - IdVendedor disponible para consultas adicionales si se necesita
        /// - Reducción significativa de datos transferidos y joins ejecutados
        ///
        /// Validaciones y consideraciones:
        /// - Puede ser null si la ventanilla no tiene vendedor asignado (temporal)
        /// - Debe referenciar un vendedor válido y activo cuando tiene valor
        /// - Se valida integridad referencial en la base de datos
        /// - Cambios requieren coordinación con gestión de personal
        ///
        /// Casos de uso:
        /// - Mostrar "Ventanilla 3" sin necesidad de "Atendido por Juan Pérez"
        /// - Listados donde solo importa la ventanilla, no el vendedor específico
        /// - Optimización de consultas frecuentes que no requieren datos del vendedor
        /// - Base para consultas posteriores del vendedor cuando sea necesario
        /// </remarks>
        public int? IdVendedor { get; set; }
    }
}
