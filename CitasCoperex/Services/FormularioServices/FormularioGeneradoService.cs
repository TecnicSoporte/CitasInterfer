using AutoMapper;
using CitasCoperex.DTOs.FormulariosDTO;
using CitasCoperex.Models;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Services.FormularioServices
{
    /// <summary>
    /// Servicio para la gestión de formularios generados con tokens únicos asociados a citas.
    /// Proporciona funcionalidades para crear formularios con tokens seguros y recuperar información de citas mediante tokens.
    /// </summary>
    /// <remarks>
    /// Este servicio implementa la funcionalidad core del sistema de acceso mediante tokens:
    /// - Creación de formularios con tokens únicos generados automáticamente
    /// - Recuperación de información completa de citas usando tokens como identificador
    /// - Validación automática de vigencia de tokens basada en fechas de expiración
    /// - Carga optimizada de navegaciones para proporcionar contexto completo
    ///
    /// Propósito del sistema de tokens:
    /// - Permitir acceso a información de citas sin requerir autenticación tradicional
    /// - Proporcionar enlaces seguros que pueden enviarse por correo electrónico
    /// - Controlar el acceso temporal mediante fechas de expiración
    /// - Facilitar consulta de información de citas por parte de clientes
    ///
    /// Integración con el flujo de citas:
    /// - CitaCompletaService crea formularios después de generar citas exitosamente
    /// - EmailService incluye tokens en correos de confirmación enviados a clientes
    /// - Interfaces públicas usan tokens para mostrar información sin login
    /// - Sistema de expiración previene uso indefinido de enlaces antiguos
    ///
    /// Seguridad implementada:
    /// - Tokens GUID únicos con probabilidad de duplicación prácticamente nula
    /// - Validación automática de expiración en cada consulta
    /// - No almacenamiento de información sensible en el token mismo
    /// - Acceso limitado solo a información de la cita específica asociada
    ///
    /// Dependencias del servicio:
    /// - CitasCoperexContext: Acceso a base de datos para operaciones CRUD
    /// - IMapper (AutoMapper): Mapeo entre entidades y DTOs con configuraciones especializadas
    /// - Configuraciones de mapeo específicas para generación automática de tokens y fechas
    ///
    /// Optimizaciones de rendimiento:
    /// - Uso de Include/ThenInclude para eager loading de navegaciones complejas
    /// - Consultas específicas que cargan solo la información necesaria
    /// - Mapeo automático con AutoMapper para conversión eficiente
    /// - Creación manual de DTOs de respuesta para garantizar inclusión de datos críticos
    /// </remarks>
    public class FormularioGeneradoService : IFormularioGeneradoService
    {
        private readonly CitasCoperexContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// Inicializa una nueva instancia del servicio con las dependencias requeridas.
        /// </summary>
        /// <param name="context">Contexto de base de datos para operaciones de persistencia</param>
        /// <param name="mapper">AutoMapper para conversión entre entidades y DTOs</param>
        public FormularioGeneradoService(CitasCoperexContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// Crea un nuevo formulario generado con token único asociado a una cita específica.
        /// </summary>
        /// <param name="formularioDto">DTO con información para crear el formulario (IdCita y FechaExpiracion)</param>
        /// <returns>DTO con información completa del formulario creado incluyendo el token generado</returns>
        /// <remarks>
        /// Este método implementa la creación de formularios con las siguientes características:
        ///
        /// Proceso de creación:
        /// 1. AutoMapper convierte FormularioGeneradoCreateDto a entidad FormulariosGenerado
        /// 2. Se genera automáticamente un token único (Guid.NewGuid())
        /// 3. Se establece automáticamente FechaCreacion como DateTime.Now
        /// 4. Se persiste en base de datos y se obtiene ID auto-generado
        /// 5. Se retorna DTO con toda la información incluyendo token generado
        ///
        /// Configuración automática por AutoMapper:
        /// - Id: Se ignora en mapeo (auto-generado por base de datos)
        /// - Token: Se genera automáticamente como Guid.NewGuid()
        /// - FechaCreacion: Se establece automáticamente como DateTime.Now
        /// - FechaExpiracion: Se toma del DTO de entrada o puede ser null
        /// - IdCita: Se mapea directamente desde el DTO de entrada
        ///
        /// Validaciones implícitas:
        /// - IdCita debe referenciar una cita válida existente (integridad referencial)
        /// - FechaExpiracion puede ser null (token sin expiración) o fecha futura
        /// - Token generado es único con probabilidad prácticamente nula de duplicación
        ///
        /// Construcción manual del DTO de respuesta:
        /// - Se crea manualmente para garantizar que incluya el token generado
        /// - Evita problemas de mapeo automático que podrían omitir el token
        /// - Proporciona control total sobre qué información se retorna
        /// - Asegura que el cliente reciba el token para inclusión en correos
        ///
        /// Uso típico en CitaCompletaService:
        /// - Se llama después de crear exitosamente una cita completa
        /// - FechaExpiracion típicamente se establece como DateTime.Now.AddDays(30)
        /// - El token retornado se incluye en el correo de confirmación
        /// - Permite al cliente acceder a información de la cita usando solo el token
        ///
        /// Consideraciones de seguridad:
        /// - El token no contiene información sensible en su estructura
        /// - Su conocimiento permite acceso solo a información de la cita asociada
        /// - La expiración limita la ventana temporal de acceso
        /// - No se requiere almacenamiento adicional de credenciales por parte del cliente
        /// </remarks>
        /// <exception cref="DbUpdateException">Si hay problemas de integridad referencial o persistencia</exception>
        /// <exception cref="ArgumentException">Si el IdCita no existe o es inválido</exception>
        public async Task<FormularioGeneradoReadDto> CrearFormularioAsync(FormularioGeneradoCreateDto formularioDto)
        {
            var formulario = _mapper.Map<FormulariosGenerado>(formularioDto);
            _context.FormulariosGenerados.Add(formulario);
            await _context.SaveChangesAsync();

            // Se Crea el DTO manualmente para asegurar que incluya el token
            return new FormularioGeneradoReadDto
            {
                Id = formulario.Id,
                IdCita = formulario.IdCita,
                Token = formulario.Token,
                FechaCreacion = formulario.FechaCreacion,
                FechaExpiracion = formulario.FechaExpiracion
            };
        }

        /// <summary>
        /// Recupera información completa de una cita usando su token único asociado.
        /// </summary>
        /// <param name="token">Token GUID único que identifica el formulario generado</param>
        /// <returns>DTO con información completa de la cita y validación de vigencia, o null si no existe</returns>
        /// <remarks>
        /// Este método implementa la funcionalidad principal de acceso público mediante tokens:
        ///
        /// Proceso de consulta:
        /// 1. Busca formulario por token exacto en base de datos
        /// 2. Carga eager loading de toda la información relacionada de la cita
        /// 3. AutoMapper convierte a FormularioGeneradoByTokenDto con validación automática
        /// 4. EsValido se calcula automáticamente comparando fechas de expiración
        /// 5. Se incluye información completa de cita, cliente, horario y ventanilla
        ///
        /// Navegaciones cargadas mediante Include/ThenInclude:
        /// - IdCitaNavigation: Información básica de la cita
        /// - IdClienteNavigation: Datos del cliente (nombre, teléfono, email, CUI)
        /// - IdHorarioVentanillaNavigation: Asignación de horario y ventanilla
        /// - IdHorarioNavigation: Información temporal (fecha, hora inicio, hora fin)
        /// - IdVentanillaNavigation: Información de ventanilla y vendedor asignado
        ///
        /// Validación automática de vigencia:
        /// - AutoMapper calcula EsValido: FechaExpiracion == null || FechaExpiracion > DateTime.Now
        /// - Tokens sin FechaExpiracion se consideran válidos indefinidamente
        /// - Tokens expirados se marcan como inválidos pero se retorna la información
        /// - El cliente puede decidir cómo manejar tokens expirados
        ///
        /// Información incluida en la respuesta:
        /// - Token: GUID original para referencia
        /// - EsValido: Booleano indicando vigencia actual del token
        /// - Cita: CitaReadDto con información completa incluyendo:
        ///   - Datos del cliente completos
        ///   - Información de horario con fecha y horas
        ///   - Datos de ventanilla y vendedor asignado
        ///   - Estado de la cita y observaciones
        ///
        /// Casos de uso del método:
        /// - Acceso público a información de citas desde correos electrónicos
        /// - Validación de tokens en interfaces web sin autenticación
        /// - Consulta de información completa para confirmación o modificación
        /// - Verificación de vigencia antes de mostrar información sensible
        ///
        /// Optimizaciones de rendimiento:
        /// - Single query con múltiples Include para cargar toda la información necesaria
        /// - Uso de FirstOrDefaultAsync para búsqueda eficiente por índice de token
        /// - Eager loading previene N+1 queries al acceder a navegaciones
        /// - AutoMapper optimizado para conversión rápida de entidades complejas
        ///
        /// Consideraciones de seguridad:
        /// - Solo se puede acceder a información de la cita específica asociada al token
        /// - No se exponen tokens de otras citas o información de otros clientes
        /// - La validación de vigencia previene uso de tokens antiguos
        /// - Información sensible limitada a lo necesario para el propósito de la cita
        ///
        /// Manejo de errores:
        /// - Retorna null si el token no existe (no se encontró formulario)
        /// - No lanza excepciones por tokens inválidos o expirados
        /// - Permite al cliente manejar graciosamente casos de tokens no encontrados
        /// - Include anidados están protegidos contra navegaciones null
        /// </remarks>
        public async Task<FormularioGeneradoByTokenDto?> ObtenerPorTokenAsync(Guid token)
        {
            var formulario = await _context.FormulariosGenerados
                .Include(f => f.IdCitaNavigation)
                    .ThenInclude(c => c.IdClienteNavigation)
                .Include(f => f.IdCitaNavigation)
                    .ThenInclude(c => c.IdHorarioVentanillaNavigation)
                        .ThenInclude(hv => hv.IdHorarioNavigation)
                .Include(f => f.IdCitaNavigation)
                    .ThenInclude(c => c.IdHorarioVentanillaNavigation)
                        .ThenInclude(hv => hv.IdVentanillaNavigation)
                .FirstOrDefaultAsync(f => f.Token == token);

            return formulario != null ? _mapper.Map<FormularioGeneradoByTokenDto>(formulario) : null;
        }
    }
}
