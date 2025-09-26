namespace CitasCoperex.DTOs.ClientesDTOs
{
    /// <summary>
    /// DTO para leer y mostrar información completa de clientes existentes en el sistema.
    /// Se utiliza para consultas y respuestas donde se necesita mostrar datos del cliente.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Mostrar información de clientes en listados y consultas
    /// - Incluir datos del cliente en navegaciones de otros DTOs (como CitaReadDto)
    /// - Respuestas de API que requieren información completa del cliente
    /// - Mostrar datos en interfaces de usuario sin exponer información sensible
    ///
    /// Características importantes:
    /// - Solo contiene datos de lectura, no incluye validaciones de entrada
    /// - El CUI se muestra para identificación pero ya está validado
    /// - Incluye información de auditoría (FechaRegistro, Estado)
    /// - Se mapea automáticamente desde la entidad Cliente usando AutoMapper
    ///
    /// Relaciones en el sistema:
    /// - Usado como navegación en CitaReadDto para mostrar datos del cliente
    /// - Generado a partir de ClienteCreateDto después de persistir en base de datos
    /// - Incluido en respuestas de CrearCitaCompletaAsync del CitaCompletaService
    /// </remarks>
    public class ClienteReadDto
    {
        /// <summary>
        /// Identificador único del cliente en el sistema.
        /// </summary>
        /// <value>ID auto-generado por la base de datos al crear el cliente</value>
        /// <remarks>
        /// Este ID se utiliza como clave primaria y para establecer relaciones
        /// con otras entidades como Cita. Es único e inmutable.
        /// </remarks>
        public int Id { get; set; }

        /// <summary>
        /// Nombre completo del cliente.
        /// </summary>
        /// <value>Nombre y apellidos completos del cliente registrado</value>
        /// <remarks>
        /// Campo obligatorio que contiene el nombre completo tal como fue registrado.
        /// Se utiliza para:
        /// - Identificación del cliente en interfaces de usuario
        /// - Comunicaciones personalizadas (correos, notificaciones)
        /// - Documentos y reportes del sistema
        /// </remarks>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Número de teléfono del cliente.
        /// </summary>
        /// <value>Teléfono de contacto de 8 dígitos o null si no se proporcionó</value>
        /// <remarks>
        /// Campo opcional que siguió validación de formato guatemalteco (8 dígitos) al crearse.
        /// Se utiliza para:
        /// - Comunicaciones directas con el cliente
        /// - Confirmaciones de citas por SMS (futuras implementaciones)
        /// - Contacto de emergencia o aclaraciones
        /// </remarks>
        public string? Telefono { get; set; }

        /// <summary>
        /// Dirección de correo electrónico del cliente.
        /// </summary>
        /// <value>Email válido o null si no se proporcionó</value>
        /// <remarks>
        /// Campo opcional que siguió validación de formato al crearse.
        /// Se utiliza para:
        /// - Envío de confirmaciones de citas
        /// - Comunicaciones importantes del sistema
        /// - Notificaciones de cambios o actualizaciones
        /// - Recuperación de información de citas mediante token
        /// </remarks>
        public string? Email { get; set; }

        /// <summary>
        /// Código Único de Identificación guatemalteco del cliente.
        /// </summary>
        /// <value>CUI de 13 dígitos validado y único en el sistema</value>
        /// <remarks>
        /// Campo obligatorio y único que identifica al cliente de manera inequívoca.
        ///
        /// Características del CUI mostrado:
        /// - Ya fue validado matemáticamente (dígito verificador correcto)
        /// - Códigos de departamento y municipio verificados
        /// - Único en toda la base de datos (no hay duplicados)
        /// - Se utiliza para control de restricciones temporales (24 horas entre citas)
        ///
        /// Usos en el sistema:
        /// - Identificación única del cliente
        /// - Prevención de citas múltiples en período de 24 horas
        /// - Auditoría y trazabilidad de operaciones
        /// - Búsqueda y recuperación de información del cliente
        /// </remarks>
        public string? Cui { get; set; }

        /// <summary>
        /// Fecha y hora de registro del cliente en el sistema.
        /// </summary>
        /// <value>Timestamp de cuando se registró el cliente por primera vez</value>
        /// <remarks>
        /// Campo de auditoría que se establece automáticamente al crear el cliente.
        ///
        /// Propósitos:
        /// - Auditoría: Saber cuándo se registró cada cliente
        /// - Reportes: Análisis temporal de registros de clientes
        /// - Historial: Trazabilidad de la actividad del sistema
        /// - Estadísticas: Métricas de crecimiento de la base de clientes
        ///
        /// Nota: Esta fecha no cambia nunca después del registro inicial.
        /// </remarks>
        public DateTime FechaRegistro { get; set; }

        /// <summary>
        /// Estado actual del cliente en el sistema.
        /// </summary>
        /// <value>true si el cliente está activo, false si está inactivo/bloqueado</value>
        /// <remarks>
        /// Campo de control administrativo que determina si el cliente puede usar el sistema.
        ///
        /// Estados posibles:
        /// - true (Activo): El cliente puede crear nuevas citas y usar normalmente el sistema
        /// - false (Inactivo): El cliente está bloqueado y no puede crear citas
        ///
        /// Razones para estado inactivo:
        /// - Suspensión administrativa
        /// - Problemas de comportamiento o abuso del sistema
        /// - Solicitud del propio cliente para desactivar su cuenta
        /// - Procesos de limpieza de datos antiguos
        ///
        /// Solo clientes activos (Estado = true) pueden aparecer en operaciones normales
        /// como CrearCitaCompletaAsync.
        /// </remarks>
        public bool Estado { get; set; }
    }
}
