using CitasCoperex.DTOs.CitaDTOs;

namespace CitasCoperex.DTOs.FormulariosDTO
{
    /// <summary>
    /// DTO para leer y mostrar información completa de formularios generados existentes.
    /// Proporciona acceso a todos los datos del formulario incluyendo tokens, fechas y cita asociada.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Consultar formularios generados existentes en el sistema
    /// - Mostrar información administrativa de tokens y su estado
    /// - Proporcionar datos completos para gestión y auditoría de formularios
    /// - Incluir información de la cita asociada para contexto completo
    ///
    /// Diferencias con otros DTOs de formulario:
    /// - FormularioGeneradoCreateDto: Para crear nuevos formularios
    /// - FormularioGeneradoByTokenDto: Para validar y consultar por token específico
    /// - FormularioGeneradoReadDto: Para mostrar información completa administrativa
    ///
    /// Casos de uso típicos:
    /// - Listados administrativos de formularios generados
    /// - Auditoría de tokens emitidos y su estado
    /// - Respuestas después de crear formularios exitosamente
    /// - Consultas que requieren información completa del formulario y cita
    ///
    /// Navegaciones incluidas:
    /// - Cita: Información completa de la cita asociada con cliente, horario y ventanilla
    /// - Se mapea desde FormulariosGenerado.IdCitaNavigation usando AutoMapper
    ///
    /// Consideraciones de seguridad:
    /// - Incluye el token completo, por lo que debe usarse cuidadosamente
    /// - Apropiado para contextos administrativos internos
    /// - No debe exponerse públicamente sin validación de permisos
    /// </remarks>
    public class FormularioGeneradoReadDto
    {
        /// <summary>
        /// Identificador único del formulario generado en el sistema.
        /// </summary>
        /// <value>ID auto-generado por la base de datos al crear el formulario</value>
        /// <remarks>
        /// Este ID se utiliza como clave primaria para identificar específicamente
        /// cada formulario generado en el sistema.
        ///
        /// Características:
        /// - Auto-generado por la base de datos (Identity)
        /// - Único e inmutable después de la creación
        /// - Usado para operaciones CRUD internas del sistema
        /// - Diferente del Token que se usa para acceso público
        ///
        /// No se debe confundir con el Token que es lo que se expone públicamente
        /// para acceso del cliente.
        /// </remarks>
        public int Id { get; set; }

        /// <summary>
        /// Identificador de la cita asociada a este formulario.
        /// </summary>
        /// <value>ID de la cita que debe existir en el sistema</value>
        /// <remarks>
        /// Este campo establece la relación directa entre el formulario y la cita.
        ///
        /// Propósitos:
        /// - Vincular el formulario con información específica de una cita
        /// - Permitir navegación desde formulario hacia datos de la cita
        /// - Facilitar consultas y joins en operaciones de base de datos
        /// - Garantizar integridad referencial con la tabla de citas
        ///
        /// La navegación completa está disponible en la propiedad Cita que incluye
        /// toda la información de la cita, cliente, horario y ventanilla.
        /// </remarks>
        public int IdCita { get; set; }

        /// <summary>
        /// Token único generado automáticamente para acceso al formulario.
        /// </summary>
        /// <value>GUID único que identifica y permite acceso al formulario</value>
        /// <remarks>
        /// Este token es el mecanismo principal de acceso público al formulario.
        ///
        /// Características del token:
        /// - Generado automáticamente como Guid.NewGuid() al crear el formulario
        /// - Único en todo el sistema con probabilidad de duplicación prácticamente nula
        /// - Se incluye en URLs enviadas por correo electrónico al cliente
        /// - Permite acceso sin autenticación adicional cuando es válido
        ///
        /// Usos del token:
        /// - Parámetro en URLs: /formulario?token=12345678-1234-1234-1234-123456789012
        /// - Identificador para FormularioGeneradoByTokenDto
        /// - Mecanismo de seguridad para acceso controlado
        /// - Clave para recuperar información de citas específicas
        ///
        /// Seguridad:
        /// - No contiene información sensible en su estructura
        /// - Su conocimiento otorga acceso a los datos de la cita asociada
        /// - Debe tratarse como información confidencial en contextos administrativos
        /// </remarks>
        public Guid Token { get; set; }

        /// <summary>
        /// Fecha y hora de creación del formulario en el sistema.
        /// </summary>
        /// <value>Timestamp de cuando se generó el formulario automáticamente</value>
        /// <remarks>
        /// Campo de auditoría establecido automáticamente al crear el formulario.
        ///
        /// Propósitos de auditoría:
        /// - Registro temporal de cuándo se emitió cada token
        /// - Análisis de patrones de generación de formularios
        /// - Trazabilidad de operaciones del sistema
        /// - Base para cálculos de vigencia relativa
        ///
        /// Características:
        /// - Se establece automáticamente como DateTime.Now en AutoMapper
        /// - Inmutable después de la creación
        /// - Usado para reportes y estadísticas temporales
        /// - Referencia para ordenamiento cronológico de formularios
        ///
        /// Relación con expiración:
        /// - Junto con FechaExpiracion determina el período de validez total
        /// - Permite calcular tiempo transcurrido desde la emisión
        /// </remarks>
        public DateTime FechaCreacion { get; set; }

        /// <summary>
        /// Fecha y hora límite de validez del formulario.
        /// </summary>
        /// <value>Fecha hasta la cual el token será válido, o null si no expira</value>
        /// <remarks>
        /// Este campo controla la validez temporal del token de acceso.
        ///
        /// Lógica de expiración:
        /// - Si tiene valor: El token expira en la fecha/hora especificada
        /// - Si es null: El token no expira automáticamente
        /// - Valor típico: FechaCreacion + 30 días
        ///
        /// Validación de vigencia:
        /// - FormularioGeneradoByTokenDto.EsValido evalúa: FechaExpiracion == null || FechaExpiracion > DateTime.Now
        /// - Tokens expirados no permiten acceso a información
        /// - La validación se realiza en tiempo real en cada consulta
        ///
        /// Gestión administrativa:
        /// - Permite identificar tokens próximos a expirar
        /// - Facilita limpieza de tokens antiguos
        /// - Soporte para políticas de renovación automática
        ///
        /// Consideraciones de negocio:
        /// - Balanza entre comodidad del usuario y seguridad del sistema
        /// - Configurable según políticas organizacionales
        /// - Extensible mediante generación de nuevos formularios
        ///
        /// Estados posibles:
        /// - Activo: FechaExpiracion > DateTime.Now
        /// - Expirado: FechaExpiracion <= DateTime.Now
        /// - Permanente: FechaExpiracion == null (no recomendado)
        /// </remarks>
        public DateTime? FechaExpiracion { get; set; }

        // Propiedad de navegación

        /// <summary>
        /// Información completa de la cita asociada a este formulario.
        /// </summary>
        /// <value>DTO con todos los datos de la cita, cliente, horario y ventanilla, o null si no existe</value>
        /// <remarks>
        /// Esta navegación proporciona acceso completo a toda la información relacionada.
        ///
        /// Información incluida a través de CitaReadDto:
        /// - Datos básicos de la cita: ID, fecha creación, estado, observaciones
        /// - Información del cliente: nombre, teléfono, email, CUI, fecha registro
        /// - Detalles del horario: fecha, hora inicio, hora fin
        /// - Información de ventanilla: número, estado, vendedor asignado
        /// - Datos del vendedor: nombre completo, contacto
        ///
        /// Ventajas de la navegación completa:
        /// - Evita consultas adicionales para obtener información relacionada
        /// - Proporciona contexto completo en una sola operación
        /// - Facilita presentación de datos integrados
        /// - Optimiza rendimiento con eager loading
        ///
        /// Mapeo en AutoMapper:
        /// - Se mapea desde FormulariosGenerado.IdCitaNavigation
        /// - Incluye todas las navegaciones anidadas automáticamente
        /// - Configurado para cargar información completa de manera eficiente
        ///
        /// Casos de uso:
        /// - Mostrar resumen completo del formulario y su contexto
        /// - Validar coherencia entre formulario y cita
        /// - Proporcionar información suficiente para decisiones administrativas
        /// - Facilitar operaciones que requieren datos completos
        ///
        /// Consideraciones:
        /// - Puede ser null si la cita fue eliminada pero el formulario persiste
        /// - Incluye información sensible que requiere control de acceso
        /// - Optimizada para contextos donde se necesita información completa
        /// </remarks>
        public CitaReadDto? Cita { get; set; }
    }
}
