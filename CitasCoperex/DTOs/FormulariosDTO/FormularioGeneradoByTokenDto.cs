using CitasCoperex.DTOs.CitaDTOs;
using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.FormulariosDTO
{
    /// <summary>
    /// DTO para consultar y validar formularios generados usando su token único.
    /// Se utiliza para verificar la validez de tokens y obtener información de citas asociadas.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Validar tokens de formularios enviados por correo electrónico
    /// - Recuperar información de citas usando el token como identificador
    /// - Verificar si un formulario aún está vigente (no expirado)
    /// - Proporcionar acceso seguro a datos de citas sin requerir autenticación adicional
    ///
    /// Contexto de uso:
    /// - Los clientes reciben tokens únicos por correo tras crear una cita
    /// - Pueden usar estos tokens para acceder a información de su cita
    /// - El sistema valida automáticamente la vigencia del token
    /// - Se incluye información completa de la cita si el token es válido
    ///
    /// Configuración de mapeo:
    /// - Se mapea desde FormulariosGenerado con validación automática de expiración
    /// - EsValido se calcula comparando FechaExpiracion con DateTime.Now
    /// - Incluye navegación completa hacia CitaReadDto para mostrar todos los datos
    ///
    /// Seguridad:
    /// - El token GUID proporciona acceso seguro sin credenciales
    /// - La validación temporal previene uso de tokens expirados
    /// - Solo se expone información de la cita específica asociada al token
    /// </remarks>
    public class FormularioGeneradoByTokenDto
    {
        /// <summary>
        /// Token único que identifica al formulario generado.
        /// </summary>
        /// <value>GUID único generado automáticamente al crear el formulario</value>
        /// <remarks>
        /// Este token se utiliza como:
        /// - Identificador único para acceder a la información de la cita
        /// - Parámetro en URLs enviadas por correo electrónico
        /// - Mecanismo de seguridad para acceso sin autenticación
        /// - Clave para recuperar datos específicos de una cita
        ///
        /// Características del token:
        /// - Generado automáticamente como Guid.NewGuid() al crear el formulario
        /// - Único en todo el sistema (probabilidad de duplicación prácticamente nula)
        /// - No contiene información sensible en sí mismo
        /// - Se incluye en URLs como: /formulario?token=12345678-1234-1234-1234-123456789012
        ///
        /// El token se envía al cliente por correo electrónico junto con la confirmación de la cita.
        /// </remarks>
        public Guid Token { get; set; }

        /// <summary>
        /// Indica si el formulario y su token siguen siendo válidos.
        /// </summary>
        /// <value>true si el token no ha expirado, false si ya expiró</value>
        /// <remarks>
        /// Esta propiedad se calcula automáticamente en el mapeo de AutoMapper mediante:
        /// .ForMember(dest => dest.EsValido, opt => opt.MapFrom(src =>
        ///     src.FechaExpiracion == null || src.FechaExpiracion > DateTime.Now))
        ///
        /// Lógica de validación:
        /// - true: Si FechaExpiracion es null (nunca expira) O si aún no ha llegado la fecha de expiración
        /// - false: Si la FechaExpiracion ya pasó (token expirado)
        ///
        /// Usos de la validación:
        /// - Determinar si mostrar la información de la cita o un mensaje de expiración
        /// - Controlar el acceso a funcionalidades del formulario
        /// - Informar al usuario sobre el estado de su token
        /// - Prevenir uso de tokens antiguos para acceso no autorizado
        ///
        /// Nota: Los tokens normalmente expiran 30 días después de su creación.
        /// </remarks>
        public bool EsValido { get; set; }

        /// <summary>
        /// Información completa de la cita asociada al formulario.
        /// </summary>
        /// <value>DTO con todos los datos de la cita, cliente, horario y ventanilla, o null si no existe</value>
        /// <remarks>
        /// Esta navegación incluye información completa de:
        /// - Datos de la cita: ID, fecha de creación, estado, observaciones
        /// - Información del cliente: nombre, teléfono, email, CUI
        /// - Detalles del horario: fecha, hora inicio, hora fin
        /// - Información de la ventanilla: número, vendedor asignado
        ///
        /// Casos de uso:
        /// - Mostrar al cliente toda la información relevante de su cita
        /// - Permitir verificación de datos sin requerir login
        /// - Facilitar modificaciones o cancelaciones usando solo el token
        /// - Proporcionar contexto completo para confirmaciones
        ///
        /// Consideraciones:
        /// - Solo se incluye si el token es válido y la cita existe
        /// - Puede ser null si el formulario existe pero la cita fue eliminada
        /// - Incluye todas las navegaciones necesarias para mostrar información completa
        /// - Se mapea desde IdCitaNavigation del FormulariosGenerado
        ///
        /// La información se presenta de forma que el cliente pueda ver todos los detalles
        /// relevantes de su cita sin necesidad de autenticación adicional.
        /// </remarks>
        public CitaReadDto? Cita { get; set; }
    }
}
