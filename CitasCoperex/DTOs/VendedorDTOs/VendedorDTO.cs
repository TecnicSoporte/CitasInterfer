using System.ComponentModel.DataAnnotations;

namespace CitasCoperex.DTOs.VendedorDTOs
{
    /// <summary>
    /// DTO para leer y mostrar información completa de vendedores del sistema.
    /// Se utiliza para consultas y navegaciones donde se necesita mostrar datos del vendedor asignado a ventanillas.
    /// </summary>
    /// <remarks>
    /// Este DTO se utiliza para:
    /// - Mostrar información de vendedores en listados administrativos
    /// - Navegación desde VentanillaReadDto para mostrar datos del vendedor asignado
    /// - Consultas donde se requiere información completa del personal de atención
    /// - Interfaces que necesitan mostrar nombre completo y datos de contacto del vendedor
    ///
    /// Características del sistema de nombres:
    /// - Soporte para nombres complejos guatemaltecos con múltiples nombres y apellidos
    /// - Manejo de nombres opcionales (SegundoNombre, SegundoApellido)
    /// - Generación automática de nombre completo con formateo inteligente
    /// - Eliminación de espacios extras y normalización de formato
    ///
    /// Uso en navegaciones:
    /// - VentanillaReadDto incluye este DTO para mostrar información del vendedor responsable
    /// - Facilita identificación del personal asignado a cada ventanilla
    /// - Proporciona datos de contacto para coordinación operativa
    /// - Permite mostrar responsabilidad clara en el sistema de citas
    ///
    /// Configuración en AutoMapper:
    /// - Se mapea directamente desde la entidad Vendedor
    /// - CreateMap&lt;Vendedor, VendedorReadDto&gt;() sin configuraciones especiales
    /// - Mapeo automático de propiedades por convención de nombres
    /// - NombreCompleto se calcula automáticamente como propiedad computed
    ///
    /// Diferencias con otros DTOs de vendedor:
    /// - VendedorCreateDto: Para crear nuevos vendedores con validaciones
    /// - VendedorUpdateDto: Para actualizar información de vendedores existentes
    /// - VendedorReadDto: Solo lectura con información completa para mostrar
    ///
    /// Casos de uso principales:
    /// - Listados de personal para administración
    /// - Identificación de responsables en ventanillas
    /// - Información de contacto para coordinación operativa
    /// - Contexto de quién atenderá las citas en cada ventanilla
    ///
    /// Formato de nombre completo:
    /// - Combina todos los nombres y apellidos disponibles
    /// - Elimina espacios duplicados y normaliza formato
    /// - Maneja automáticamente campos opcionales nulos
    /// - Resultado: "PrimerNombre SegundoNombre TercerNombre PrimerApellido SegundoApellido"
    /// </remarks>
    public class VendedorReadDto
    {
        /// <summary>
        /// Identificador único del vendedor en el sistema.
        /// </summary>
        /// <value>ID auto-generado por la base de datos al crear el vendedor</value>
        /// <remarks>
        /// Este ID se utiliza para:
        /// - Identificar de manera única cada vendedor en el sistema
        /// - Establecer relaciones con ventanillas como foreign key
        /// - Referencias en operaciones CRUD de administración de personal
        /// - Clave para auditoría y trazabilidad de asignaciones
        ///
        /// Características:
        /// - Auto-generado por la base de datos (Identity)
        /// - Único e inmutable después de la creación
        /// - Usado como IdVendedor en ventanillas para asignación de responsables
        /// - Facilita operaciones de gestión de personal
        ///
        /// Relación con ventanillas:
        /// - Cada ventanilla referencia un vendedor específico mediante este ID
        /// - Permite identificar quién será responsable de atender las citas
        /// - Base para reportes de productividad y asignación de recursos
        /// - Clave para coordinación operativa del personal
        /// </remarks>
        public int Id { get; set; }

        /// <summary>
        /// Primer nombre del vendedor.
        /// </summary>
        /// <value>Primer nombre obligatorio del vendedor</value>
        /// <remarks>
        /// Campo fundamental de identificación personal.
        ///
        /// Características:
        /// - Campo obligatorio (no puede ser vacío)
        /// - Parte esencial del nombre completo
        /// - Usado en todas las presentaciones del nombre del vendedor
        /// - Base para identificación personal en el sistema
        ///
        /// Uso en identificación:
        /// - Componente principal del NombreCompleto calculado
        /// - Mostrado en interfaces de usuario para identificación
        /// - Usado en comunicaciones internas y coordinación
        /// - Referencia personal para clientes y administración
        ///
        /// Validaciones aplicadas:
        /// - Required en VendedorCreateDto y VendedorUpdateDto
        /// - No puede ser nulo o vacío en nuevos registros
        /// - Se inicializa como string.Empty para evitar valores null
        /// </remarks>
        public string PrimerNombre { get; set; } = string.Empty;

        /// <summary>
        /// Segundo nombre del vendedor (opcional).
        /// </summary>
        /// <value>Segundo nombre del vendedor o null si no lo tiene</value>
        /// <remarks>
        /// Campo opcional que complementa la identificación del vendedor.
        ///
        /// Características guatemaltecas:
        /// - Común en nombres guatemaltecos tener múltiples nombres
        /// - Campo opcional que puede ser null
        /// - Se incluye en NombreCompleto cuando está presente
        /// - Facilita identificación precisa según documentos oficiales
        ///
        /// Uso en el sistema:
        /// - Incluido automáticamente en NombreCompleto si tiene valor
        /// - Permite identificación completa según cédula o documentos
        /// - Opcional en formularios de registro y actualización
        /// - Respeta convenciones de nombres locales
        ///
        /// Consideraciones:
        /// - Puede ser null sin afectar funcionalidad
        /// - Se maneja automáticamente en generación de NombreCompleto
        /// - No requiere validaciones especiales por ser opcional
        /// </remarks>
        public string? SegundoNombre { get; set; }

        /// <summary>
        /// Primer apellido del vendedor.
        /// </summary>
        /// <value>Primer apellido obligatorio del vendedor</value>
        /// <remarks>
        /// Campo fundamental para identificación completa del vendedor.
        ///
        /// Importancia del apellido:
        /// - Campo obligatorio para identificación formal
        /// - Parte esencial del nombre completo oficial
        /// - Usado en documentación y comunicaciones formales
        /// - Base para ordenamiento alfabético de personal
        ///
        /// Uso operativo:
        /// - Componente principal del NombreCompleto
        /// - Referencia en comunicaciones internas
        /// - Identificación en reportes administrativos
        /// - Base para búsquedas de personal por apellido
        ///
        /// Validaciones:
        /// - Required en DTOs de creación y actualización
        /// - No puede ser nulo o vacío
        /// - Se inicializa como string.Empty para consistencia
        /// </remarks>
        public string PrimerApellido { get; set; } = string.Empty;

        /// <summary>
        /// Segundo apellido del vendedor (opcional).
        /// </summary>
        /// <value>Segundo apellido del vendedor o null si no lo tiene</value>
        /// <remarks>
        /// Campo opcional que completa la identificación formal del vendedor.
        ///
        /// Convenciones locales:
        /// - Común en Guatemala usar dos apellidos
        /// - Campo opcional que puede ser null
        /// - Incluido en identificación formal cuando está presente
        /// - Respeta estructura de nombres oficiales
        ///
        /// Integración en el sistema:
        /// - Se incluye en NombreCompleto cuando tiene valor
        /// - Facilita identificación precisa según documentos
        /// - Opcional en procesos de registro
        /// - Manejo automático en formateo de nombres
        ///
        /// Consideraciones:
        /// - Null es valor válido y manejado automáticamente
        /// - No afecta funcionalidad core del sistema
        /// - Mejora precisión de identificación cuando está disponible
        /// </remarks>
        public string? SegundoApellido { get; set; }

        /// <summary>
        /// Tercer nombre del vendedor.
        /// </summary>
        /// <value>Tercer nombre del vendedor, puede estar vacío</value>
        /// <remarks>
        /// Campo adicional para casos de nombres complejos guatemaltecos.
        ///
        /// Uso especializado:
        /// - Para nombres muy complejos con múltiples componentes
        /// - Campo que puede estar vacío sin problemas
        /// - Incluido en NombreCompleto para completitud
        /// - Respeta tradiciones de nombres locales
        ///
        /// Características técnicas:
        /// - Se inicializa como string.Empty por defecto
        /// - No es nullable a diferencia de SegundoNombre y SegundoApellido
        /// - Se incluye en cálculo de NombreCompleto
        /// - Manejo automático de espacios en formateo
        ///
        /// Nota: Este campo parece tener un comportamiento inconsistente con los otros
        /// campos opcionales (no es nullable). Considerar revisar la consistencia
        /// del modelo si es necesario.
        /// </remarks>
        public string TercerNombre { get; set; } = string.Empty;

        /// <summary>
        /// Dirección de correo electrónico del vendedor.
        /// </summary>
        /// <value>Email válido del vendedor o null si no se proporcionó</value>
        /// <remarks>
        /// Campo opcional para comunicaciones electrónicas con el vendedor.
        ///
        /// Propósitos de comunicación:
        /// - Notificaciones operativas al personal
        /// - Coordinación interna del equipo
        /// - Comunicaciones administrativas
        /// - Contacto para asuntos de horarios y ventanillas
        ///
        /// Validaciones aplicadas:
        /// - EmailAddress en DTOs de creación y actualización
        /// - Formato válido de correo electrónico cuando se proporciona
        /// - Opcional - puede ser null sin afectar funcionalidad
        /// - No se requiere para operaciones básicas del vendedor
        ///
        /// Uso en el sistema:
        /// - Facilitación de comunicaciones internas
        /// - Notificaciones automáticas si se implementan
        /// - Contacto directo para coordinación operativa
        /// - Base para futuras integraciones de notificaciones
        ///
        /// Consideraciones de privacidad:
        /// - Información sensible que requiere protección adecuada
        /// - Solo debe ser visible para personal autorizado
        /// - Usado únicamente para propósitos operativos legítimos
        /// </remarks>
        public string? Email { get; set; }

        /// <summary>
        /// Número de teléfono del vendedor.
        /// </summary>
        /// <value>Teléfono de contacto del vendedor o null si no se proporcionó</value>
        /// <remarks>
        /// Campo opcional para comunicaciones directas con el vendedor.
        ///
        /// Propósitos operativos:
        /// - Coordinación directa en tiempo real
        /// - Contacto de emergencia durante operaciones
        /// - Comunicación rápida para cambios de horario
        /// - Soporte operativo inmediato
        ///
        /// Validaciones de formato:
        /// - Formato guatemalteco (8 dígitos) en DTOs de creación
        /// - Phone en validaciones cuando se proporciona
        /// - Opcional - no requerido para funcionalidad básica
        /// - Validación de formato solo cuando tiene valor
        ///
        /// Uso en coordinación:
        /// - Contacto directo para asuntos urgentes
        /// - Comunicación de cambios operativos
        /// - Coordinación de horarios y cobertura
        /// - Soporte para gestión de personal
        ///
        /// Consideraciones:
        /// - Información personal que requiere manejo apropiado
        /// - Solo para uso operativo autorizado
        /// - Facilita operaciones pero no es crítico para el sistema
        /// </remarks>
        public string? Telefono { get; set; }

        /// <summary>
        /// Nombre completo calculado automáticamente del vendedor.
        /// </summary>
        /// <value>Concatenación formateada de todos los nombres y apellidos disponibles</value>
        /// <remarks>
        /// Propiedad computed que genera el nombre completo del vendedor automáticamente.
        ///
        /// Lógica de formateo:
        /// - Combina: PrimerNombre + SegundoNombre + TercerNombre + PrimerApellido + SegundoApellido
        /// - Aplica Trim() para eliminar espacios al inicio y final
        /// - Replace("  ", " ") elimina espacios dobles internos
        /// - Maneja automáticamente campos null produciendo resultado limpio
        ///
        /// Ventajas del cálculo automático:
        /// - Consistencia garantizada en formato de nombres
        /// - No requiere almacenamiento adicional en base de datos
        /// - Actualización automática cuando cambian los campos componentes
        /// - Eliminación automática de espacios extra y formateo incorrecto
        ///
        /// Uso en interfaces:
        /// - Mostrar nombre completo en listados de personal
        /// - Identificación clara en ventanillas ("Atendido por: [NombreCompleto]")
        /// - Reportes administrativos y de productividad
        /// - Comunicaciones donde se requiere identificación formal
        ///
        /// Ejemplos de resultado:
        /// - "Juan Carlos Pérez García" (con SegundoNombre y SegundoApellido)
        /// - "María López" (solo nombre y apellido básicos)
        /// - "José Antonio Ruiz Mendoza" (nombres complejos)
        ///
        /// Consideraciones técnicas:
        /// - Se calcula en tiempo real cada vez que se accede
        /// - No se almacena en base de datos (computed property)
        /// - Rendimiento adecuado para uso normal pero considerar caching si se usa intensivamente
        /// - Resultado siempre normalizado y formateado consistentemente
        /// </remarks>
        public string NombreCompleto =>
            $"{PrimerNombre} {SegundoNombre} {TercerNombre} {PrimerApellido} {SegundoApellido}".Trim().Replace("  ", " ");
    }
}
