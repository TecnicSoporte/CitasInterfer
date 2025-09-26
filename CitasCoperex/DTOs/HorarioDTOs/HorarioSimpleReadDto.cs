namespace CitasCoperex.DTOs.HorarioDTOs
{
    /// <summary>
    /// DTO para leer información básica de horarios sin navegaciones complejas.
    /// Se utiliza como navegación en otros DTOs donde se necesita información simple del horario.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Navegaciones en HorarioVentanillaReadDto para mostrar datos básicos del horario
    /// - Consultas donde solo se requiere información temporal del horario
    /// - Optimizar rendimiento evitando cargar navegaciones innecesarias
    /// - Proporcionar información suficiente para identificación y presentación
    ///
    /// Diferencias con otros DTOs de horario:
    /// - HorarioReadDto: Incluye navegaciones complejas y relaciones
    /// - HorarioDisponibleDto: Se enfoca en disponibilidad de ventanillas
    /// - HorarioSimpleReadDto: Solo información básica temporal
    ///
    /// Casos de uso principales:
    /// - Navegación desde HorarioVentanilla para mostrar datos del horario asociado
    /// - Listados simples donde no se necesita información de relaciones
    /// - Componentes de UI que solo requieren mostrar fecha y horas
    /// - Optimización de queries donde las navegaciones complejas son innecesarias
    ///
    /// Mapeo en AutoMapper:
    /// - Se mapea directamente desde la entidad Horario
    /// - CreateMap&lt;Horario, HorarioSimpleReadDto&gt;() sin configuraciones especiales
    /// - Mapeo automático de propiedades por convención de nombres
    ///
    /// Ventajas de simplicidad:
    /// - Reduce transferencia de datos innecesarios
    /// - Mejora rendimiento al evitar joins complejos
    /// - Facilita caching por su estructura simple
    /// - Apropiado para navegaciones donde el contexto completo no es necesario
    ///
    /// Relación con HorarioVentanillaReadDto:
    /// - Se usa como propiedad de navegación Horario
    /// - Proporciona contexto temporal suficiente sin sobrecarga
    /// - Permite identificar el bloque horario asociado a cada asignación
    /// </remarks>
    public class HorarioSimpleReadDto
    {
        /// <summary>
        /// Identificador único del horario en el sistema.
        /// </summary>
        /// <value>ID auto-generado por la base de datos al crear el horario</value>
        /// <remarks>
        /// Este ID se utiliza para:
        /// - Identificar de manera única cada horario en el sistema
        /// - Establecer relaciones con HorarioVentanilla
        /// - Referencias en operaciones CRUD cuando se necesita el horario completo
        /// - Clave para navegación hacia información más detallada si es necesario
        ///
        /// Características:
        /// - Auto-generado por la base de datos (Identity)
        /// - Único e inmutable después de la creación
        /// - Usado como foreign key en tablas relacionadas
        /// - Facilita operaciones de auditoría y trazabilidad
        ///
        /// En el contexto de navegaciones:
        /// - Permite identificar específicamente el horario asociado
        /// - Facilita consultas adicionales si se requiere más información
        /// - Clave para operaciones de actualización o eliminación
        /// </remarks>
        public int Id { get; set; }

        /// <summary>
        /// Fecha del horario.
        /// </summary>
        /// <value>Fecha específica del bloque horario</value>
        /// <remarks>
        /// Esta fecha define:
        /// - El día específico al que corresponde este horario
        /// - Base para filtrado y agrupación de horarios por fecha
        /// - Información temporal fundamental para presentación al usuario
        /// - Referencia para validaciones de fechas futuras
        ///
        /// Propósitos principales:
        /// - Mostrar al usuario la fecha del horario en interfaces
        /// - Permitir agrupación de horarios por día
        /// - Facilitar filtrado temporal en consultas
        /// - Proporcionar contexto completo del bloque temporal
        ///
        /// Uso en navegaciones:
        /// - HorarioVentanillaReadDto usa esta fecha para mostrar cuándo ocurre la asignación
        /// - Permite al usuario entender el contexto temporal completo
        /// - Facilita ordenamiento cronológico de asignaciones
        ///
        /// Consideraciones:
        /// - Formato DateOnly para precisión temporal sin componente horario
        /// - Usado junto con HoraInicio y HoraFin para definir el bloque completo
        /// - Permite validaciones de coherencia temporal
        /// </remarks>
        public DateOnly Fecha { get; set; }

        /// <summary>
        /// Hora de inicio del bloque horario.
        /// </summary>
        /// <value>Hora específica de inicio del horario</value>
        /// <remarks>
        /// Esta hora define:
        /// - El momento exacto de inicio del bloque de tiempo
        /// - Límite inferior del rango temporal del horario
        /// - Información esencial para presentación y ordenamiento
        /// - Referencia para cálculos de duración del bloque
        ///
        /// Características temporales:
        /// - Formato TimeOnly para precisión horaria sin fecha
        /// - Usado para ordenamiento cronológico de horarios del mismo día
        /// - Combinado con Fecha proporciona timestamp completo de inicio
        /// - Base para validaciones de solapamiento de horarios
        ///
        /// Uso en interfaces:
        /// - Mostrar al usuario el horario específico de inicio
        /// - Facilitar selección de horarios en orden cronológico
        /// - Proporcionar información temporal precisa
        /// - Permitir cálculos de duración (HoraFin - HoraInicio)
        ///
        /// En el contexto de navegaciones:
        /// - HorarioVentanillaReadDto usa esta información para mostrar cuándo inicia la asignación
        /// - Permite entender el rango temporal completo del servicio
        /// - Facilita coordinación de horarios múltiples
        /// </remarks>
        public TimeOnly HoraInicio { get; set; }

        /// <summary>
        /// Hora de finalización del bloque horario.
        /// </summary>
        /// <value>Hora específica de finalización del horario</value>
        /// <remarks>
        /// Esta hora define:
        /// - El momento exacto de finalización del bloque de tiempo
        /// - Límite superior del rango temporal del horario
        /// - Información complementaria para duración total del servicio
        /// - Referencia para validaciones de horarios consecutivos
        ///
        /// Propósitos funcionales:
        /// - Definir la duración completa del bloque temporal
        /// - Proporcionar información sobre el tiempo total disponible
        /// - Facilitar planificación de recursos y personal
        /// - Permitir validaciones de coherencia temporal
        ///
        /// Cálculos y validaciones:
        /// - Duración total: HoraFin - HoraInicio
        /// - Validación: HoraFin debe ser mayor que HoraInicio
        /// - Coordinación con horarios adyacentes para evitar solapamientos
        /// - Base para estimaciones de capacidad temporal
        ///
        /// Uso en presentación:
        /// - Mostrar al usuario el rango temporal completo del horario
        /// - Facilitar comprensión de la duración del servicio
        /// - Proporcionar información completa para toma de decisiones
        /// - Permitir comparación de duraciones entre diferentes horarios
        ///
        /// En navegaciones:
        /// - Complementa HoraInicio para proporcionar el rango temporal completo
        /// - Usado en HorarioVentanillaReadDto para mostrar duración de asignaciones
        /// - Facilita entendimiento del contexto temporal total
        /// </remarks>
        public TimeOnly HoraFin { get; set; }
    }
}
