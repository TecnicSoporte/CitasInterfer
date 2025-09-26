using System.ComponentModel.DataAnnotations;
using CitasCoperex.Utilidades;

namespace CitasCoperex.DTOs.ClientesDTOs
{
    /// <summary>
    /// DTO para crear nuevos clientes en el sistema. Contiene toda la información necesaria
    /// para registrar un cliente que posteriormente podrá solicitar citas.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Registrar nuevos clientes en el sistema
    /// - Crear clientes internamente durante el proceso de creación de citas completas
    /// - Validar datos de clientes antes de persistir en la base de datos
    ///
    /// Validaciones implementadas:
    /// - Nombre obligatorio
    /// - Teléfono con formato válido (máximo 8 caracteres)
    /// - Email con formato válido (opcional)
    /// - CUI guatemalteco válido con validación completa usando CuiSinGuionesAttribute
    ///
    /// El sistema establece automáticamente:
    /// - FechaRegistro al momento actual
    /// - Estado como activo (true) por defecto
    /// </remarks>
    public class ClienteCreateDto
    {
        /// <summary>
        /// Nombre completo del cliente.
        /// </summary>
        /// <value>Nombre y apellidos del cliente que se registrará en el sistema</value>
        /// <remarks>
        /// Campo obligatorio que debe contener el nombre completo del cliente.
        /// Se utilizará para identificar al cliente en comunicaciones y documentos.
        /// </remarks>
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Número de teléfono del cliente.
        /// </summary>
        /// <value>Teléfono de contacto con máximo 8 dígitos</value>
        /// <remarks>
        /// Campo opcional que debe cumplir con formato de teléfono válido.
        /// Limitado a 8 caracteres siguiendo el formato telefónico guatemalteco.
        /// Se utiliza para comunicaciones y confirmaciones de citas.
        /// </remarks>
        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        [MaxLength(8, ErrorMessage = "El número de teléfono no puede exceder los 8 caracteres")]
        public string? Telefono { get; set; }

        /// <summary>
        /// Dirección de correo electrónico del cliente.
        /// </summary>
        /// <value>Email válido para comunicaciones y confirmaciones</value>
        /// <remarks>
        /// Campo opcional que debe tener formato de email válido si se proporciona.
        /// Se utiliza para enviar confirmaciones de citas y comunicaciones importantes.
        /// </remarks>
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string? Email { get; set; }

        /// <summary>
        /// Código Único de Identificación guatemalteco del cliente.
        /// </summary>
        /// <value>CUI válido de 13 dígitos que identifica únicamente al cliente</value>
        /// <remarks>
        /// Campo obligatorio y único en el sistema. Debe ser un CUI guatemalteco válido.
        /// Se valida usando CuiSinGuionesAttribute que:
        /// - Verifica formato de 13 dígitos
        /// - Valida dígito verificador matemáticamente
        /// - Verifica códigos de departamento y municipio válidos
        /// - Limpia automáticamente guiones y espacios
        ///
        /// Se utiliza para:
        /// - Identificación única del cliente
        /// - Control de restricciones temporales (24 horas entre citas)
        /// - Prevención de duplicados en el sistema
        /// </remarks>
        [Required(ErrorMessage = "El CUI es obligatorio")]
        [CuiSinGuiones]
        public string? Cui { get; set; }

        /// <summary>
        /// Fecha y hora de registro del cliente en el sistema.
        /// </summary>
        /// <value>Timestamp del momento de creación, establecido automáticamente</value>
        /// <remarks>
        /// Se establece automáticamente al momento actual cuando se crea el DTO.
        /// Utilizado para auditoría y seguimiento de registros de clientes.
        /// </remarks>
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        /// <summary>
        /// Estado del cliente en el sistema.
        /// </summary>
        /// <value>true si el cliente está activo, false si está inactivo/bloqueado</value>
        /// <remarks>
        /// Se establece como true por defecto al crear el cliente.
        /// Puede cambiar a false si el cliente es desactivado por alguna razón administrativa.
        /// Solo clientes activos pueden crear nuevas citas.
        /// </remarks>
        public bool Estado { get; set; } = true;
    }
}
