using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.FormulariosDTO
{
    /// <summary>
    /// DTO para crear formularios generados con tokens únicos asociados a citas.
    /// Se utiliza para generar tokens de acceso que se envían a los clientes por correo electrónico.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Crear formularios con tokens únicos después de generar una cita exitosamente
    /// - Establecer fechas de expiración para controlar la validez temporal del acceso
    /// - Asociar tokens a citas específicas para acceso posterior sin autenticación
    /// - Generar enlaces seguros que se incluyen en correos de confirmación
    ///
    /// Flujo típico de uso:
    /// 1. Se crea una cita exitosamente mediante CitaCompletaService
    /// 2. Se genera un FormularioGeneradoCreateDto con el ID de la cita
    /// 3. El servicio crea el formulario con token único (GUID automático)
    /// 4. El token se incluye en el correo de confirmación enviado al cliente
    /// 5. El cliente puede usar el token para acceder a su información de cita
    ///
    /// Configuración automática en AutoMapper:
    /// - Id: Se ignora (auto-generado por la base de datos)
    /// - Token: Se genera automáticamente como Guid.NewGuid()
    /// - FechaCreacion: Se establece automáticamente como DateTime.Now
    /// - FechaExpiracion: Se toma del DTO o se calcula (30 días por defecto)
    ///
    /// Seguridad y control de acceso:
    /// - Los tokens generados proporcionan acceso temporal y limitado
    /// - La expiración previene uso indefinido de enlaces antiguos
    /// - Cada token está asociado únicamente a una cita específica
    /// - No se requiere autenticación adicional para acceso via token válido
    /// </remarks>
    public class FormularioGeneradoCreateDto
    {
        /// <summary>
        /// Identificador de la cita a la cual se asociará el formulario generado.
        /// </summary>
        /// <value>ID de la cita que debe existir previamente en la base de datos</value>
        /// <remarks>
        /// Este campo es obligatorio y debe referenciar una cita válida existente.
        ///
        /// Propósitos:
        /// - Establecer la relación entre el formulario generado y la cita específica
        /// - Permitir que el token proporcione acceso a los datos de esa cita particular
        /// - Garantizar que cada formulario esté vinculado a información real del sistema
        /// - Facilitar la navegación desde FormulariosGenerado hacia Cita
        ///
        /// Validaciones:
        /// - Campo obligatorio (Required) - no puede ser 0 o nulo
        /// - Debe existir una cita con este ID en la base de datos
        /// - La cita debe estar en estado activo para generar formularios
        ///
        /// Uso en el flujo:
        /// - Se obtiene después de crear exitosamente una cita en CitaCompletaService
        /// - Se usa para crear la relación de navegación IdCitaNavigation
        /// - Permite que FormularioGeneradoByTokenDto incluya información completa de la cita
        /// </remarks>
        [Required(ErrorMessage = "El ID de la cita es requerido")]
        public int IdCita { get; set; }

        /// <summary>
        /// Fecha y hora de expiración del formulario generado.
        /// </summary>
        /// <value>Fecha límite hasta la cual el token será válido, o null para vigencia indefinida</value>
        /// <remarks>
        /// Este campo controla la validez temporal del token de acceso.
        ///
        /// Comportamiento de expiración:
        /// - Si se proporciona: El token expira en la fecha/hora especificada
        /// - Si es null: El token no expira automáticamente (vigencia indefinida)
        /// - Valor típico: DateTime.Now.AddDays(30) para 30 días de vigencia
        ///
        /// Lógica de validación:
        /// - FormularioGeneradoByTokenDto.EsValido evalúa: FechaExpiracion == null || FechaExpiracion > DateTime.Now
        /// - Tokens expirados no permiten acceso a información de citas
        /// - La validación se realiza en tiempo real en cada consulta
        ///
        /// Consideraciones de seguridad:
        /// - Evita que enlaces antiguos en correos sigan funcionando indefinidamente
        /// - Reduce riesgo de acceso no autorizado con tokens perdidos o comprometidos
        /// - Permite renovación de acceso generando nuevos formularios si es necesario
        ///
        /// Gestión en el sistema:
        /// - CitaCompletaService establece típicamente 30 días: DateTime.Now.AddDays(30)
        /// - Puede configurarse diferente según políticas de negocio
        /// - Se puede extender creando nuevos formularios para la misma cita
        ///
        /// Casos de uso especiales:
        /// - null: Para tokens permanentes (no recomendado por seguridad)
        /// - Fechas cortas: Para acceso temporal limitado (ej: 24 horas)
        /// - Fechas largas: Para procesos que requieren tiempo extendido
        /// </remarks>
        public DateTime? FechaExpiracion { get; set; }
    }
}
